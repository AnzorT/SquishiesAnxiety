// reno-plus2.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus2_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        static System.Text.RegularExpressions.Regex RX4;
        static System.Text.RegularExpressions.Regex RX5;
        static System.Text.RegularExpressions.Regex RX6;
        static System.Text.RegularExpressions.Regex RX7;
        static System.Text.RegularExpressions.Regex RX8;
        static System.Text.RegularExpressions.Regex RX9;
        static System.Text.RegularExpressions.Regex RX10;
        static System.Text.RegularExpressions.Regex RX11;
        static System.Text.RegularExpressions.Regex RX12;
        static System.Text.RegularExpressions.Regex RX13;
        // nn (reno-plus2.js:37), called directly
        static double H187(double a_143) { return Max(3D, Round((a_143 / 0.1))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("(-?[\\d.]+) (-?[\\d.]+)", "g");
RX1 = JsRegExp.Compile("fill=\"#", "g");
RX2 = JsRegExp.Compile("pit sofa|curved|conversation", "");
RX3 = JsRegExp.Compile("horseshoe|u-shaped|booth", "");
RX4 = JsRegExp.Compile("l-shaped|sectional|banquette", "");
RX5 = JsRegExp.Compile("two-seater|loveseat|2-seat|pair|bench", "");
RX6 = JsRegExp.Compile("levitat|floating|anti-grav|zero-g|hover", "");
RX7 = JsRegExp.Compile("wingback|throne", "");
RX8 = JsRegExp.Compile("tufted|chesterfield|wingback", "");
RX9 = JsRegExp.Compile("^#(e|f|d)", "i");
RX10 = JsRegExp.Compile("^#(e|f)", "i");
RX11 = JsRegExp.Compile("mascot|dancer|idol|stage", "");
RX12 = JsRegExp.Compile("<\\/svg>\\s*$", "");
RX13 = JsRegExp.Compile("^(rug2|rug|mat)$", "");
_ic = NewIC(168);
_mc = NewMC(416);
_sh = new Shape[568];
_ln = new string[][] {
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "x", "z", "h" },
new string[] { "back", "build" },
new string[] { "back", "build" },
new string[] { "rz", "op", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "act", "seats", "anim", "pad", "layers", "build" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "mat", "soft" },
new string[] { "mat" },
new string[] { "length" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "k", "n" },
new string[] { "n", "rg" },
new string[] { "rz", "op", "n" },
new string[] { "r", "bev", "mat", "soft" },
new string[] { "r" },
new string[] { "r", "rb", "soft", "mat" },
new string[] { "k", "n", "noOut" },
new string[] { "r", "soft", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft", "mat" },
new string[] { "r", "soft", "mat" },
new string[] { "r" },
new string[] { "o", "bk" },
new string[] { "back", "build" },
new string[] { "w", "d", "act", "seats", "anim", "pad", "layers", "build" },
new string[] { "x", "z", "h" },
new string[] { "k", "n" },
new string[] { "k", "n", "mat" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "k", "n" },
new string[] { "k", "n", "mat" },
new string[] { "n", "rg" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "sz", "noOut" },
new string[] { "sy", "sz" },
new string[] { "sy", "sz", "k", "n" },
new string[] { "r", "bev", "mat" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "k", "n", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "mat", "noOut" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "r", "rb", "soft", "mat" },
new string[] { "sz", "k", "n", "noOut", "shine" },
new string[] { "k", "n", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "sy", "sz", "k", "n" },
new string[] { "r", "soft", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft" },
new string[] { "r", "soft", "mat" },
new string[] { "mat" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "noOut" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "sz" },
new string[] { "k", "n" },
new string[] { "k", "n", "mat" },
new string[] { "k", "n", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft", "mat" },
new string[] { "mat" },
new string[] { "sz", "k", "n" },
new string[] { "r", "noOut", "mat" },
new string[] { "sy", "k", "n" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "mat", "noOut" },
new string[] { "r", "bev", "soft", "mat" },
new string[] { "r", "soft", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "k", "n", "shine" },
new string[] { "k", "n", "shine" },
new string[] { "sz", "sy", "k", "n", "shine" },
new string[] { "n", "mat", "rg" },
new string[] { "yaw", "r", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n", "shine" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "w", "d", "build" },
new string[] { "n", "rg" },
new string[] { "r", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "n", "rg" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "build" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "sy", "k", "n" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "ax", "sh", "c", "pts", "rings", "col", "mat" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "yaw", "r" },
new string[] { "yaw", "r", "noOut" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "noOut" },
new string[] { "noOut" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "yaw", "r" },
new string[] { "sy", "k", "n" },
new string[] { "n", "op", "rg" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "w", "d", "build" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r", "op", "noOut" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "r", "soft" },
new string[] { "r", "noOut" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "op", "rg" },
new string[] { "n" },
new string[] { "k" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "k", "n", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "k" },
new string[] { "k" },
new string[] { "n", "top" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "pts", "yaw", "rings", "col", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "defs", "svg" },
new string[] { "defs", "front" },
new string[] { "y", "r", "c" },
new string[] { "n" },
new string[] { "yaw", "r" },
new string[] { "yaw", "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "defs", "under", "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "yaw", "r", "noOut" },
new string[] { "n", "rg" },
new string[] { "k", "n" },
new string[] { "sz", "k", "n", "noOut", "shine" },
new string[] { "k", "n", "noOut" },
new string[] { "k", "n" },
new string[] { "n", "rg" },
new string[] { "rz", "n" },
new string[] { "n", "rg" },
new string[] { "sy", "sz", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "rz", "n" },
new string[] { "rz", "n" },
new string[] { "rz", "n" },
new string[] { "n" },
new string[] { "n", "op", "rg" },
new string[] { "n", "op" },
new string[] { "n", "op" },
new string[] { "k", "op" },
new string[] { "n", "op", "rg" },
new string[] { "n", "op" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "sx", "sy", "k", "n", "yaw" },
new string[] { "r", "mat", "yaw" },
new string[] { "r", "mat", "yaw" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "sz", "k" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "op" },
new string[] { "r", "op" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k" },
new string[] { "k" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "glow", "build", "fx" },
new string[] { "x", "z", "h" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "rb" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "act", "seats", "build", "fx" },
new string[] { "x", "z", "h" },
new string[] { "n", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n" },
new string[] { "rz", "n", "op" },
new string[] { "sz", "sx", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "sy" },
new string[] { "r", "mat" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "front" },
new string[] { "w", "d", "act", "seats", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "k" },
new string[] { "r" },
new string[] { "sy", "k" },
new string[] { "n", "op" },
new string[] { "n" },
new string[] { "y", "r", "c" },
new string[] { "front" },
new string[] { "w", "d", "build", "glow", "fx" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "rb" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat" },
new string[] { "sz", "k" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "rz", "n", "rg" },
new string[] { "sy", "k" },
new string[] { "front" },
new string[] { "w", "d", "act", "seats", "build", "fx" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "k", "n", "op" },
new string[] { "sz", "k", "n" },
new string[] { "r", "noOut" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "sz", "k" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "k" },
new string[] { "n", "op", "rg" },
new string[] { "k" },
new string[] { "k", "n" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topW", "build", "fx" },
new string[] { "rz", "n", "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "sy", "k" },
new string[] { "k" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "rg" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft", "mat" },
new string[] { "k" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "rz", "n", "op", "rg" },
new string[] { "sy", "sz", "k" },
new string[] { "front" },
new string[] { "w", "d", "act", "seats", "build", "fx" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "back", "build" },
new string[] { "back", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "n", "op" },
new string[] { "n", "op", "rg" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n", "op" },
new string[] { "under", "front" },
new string[] { "w", "d", "act", "layers", "seats", "build", "fx" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "yaw" },
new string[] { "r" },
new string[] { "sy", "k", "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "rb" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat" },
new string[] { "k" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "sz", "k" },
new string[] { "n", "top" },
new string[] { "defs", "under", "front" },
new string[] { "w", "d", "pad", "build", "fx" },
new string[] { "spec" },
new string[] { "spec", "live" },
new string[] { "spec", "live" },
new string[] { "conc" },
new string[] { "spec", "sx", "live" },
new string[] { "spec", "live" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec", "live", "note" },
new string[] { "MOV-011", "MOV-031", "MOV-051", "MOV-071", "MOV-091", "MOV-028", "MOV-008", "KIT-008", "LIV-091" },
new string[] { "cost", "lv", "rarity", "live", "note" },
new string[] { "royal" },
new string[] { "sx" },
new string[] { "LIV-110", "KIT-104" },
new string[] { "cost", "bonus" },
new string[] { "id", "slot", "slotName", "name", "spec", "cost", "bonus", "add" },
new string[] { "id", "name", "tier", "room", "slot", "spec" },
new string[] { "PLUS2", "ledFloor", "ledWall" }
};
Call(Named(boot_532 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc771 = _mc;
IC[] _ic528 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V solid_11 = default;
V box_12 = default;
V cush_13 = default;
V cyl_14 = default;
V ball_15 = default;
V slab_16 = default;
V slabX_17 = default;
V arcW_18 = default;
V disc_19 = default;
V pillowZ_20 = default;
V shade_21 = default;
V mix_22 = default;
V f1_23 = default;
V N_24 = default;
V em_25 = default;
V NE_26 = default;
V GOLD_27 = default;
V CH_28 = default;
V WH_29 = default;
V GL_30 = default;
double PI_31 = 0;
V IRON_32 = default;
V metal_33 = default;
V mt_34 = default;
V wd_35 = default;
V cer_36 = default;
V fb_37 = default;
V pt_38 = default;
V rep_39 = default;
V an_40 = default;
V at_41 = default;
V P2_42 = default;
V n4_43 = default;
V mtx_44 = default;
V plane_45 = default;
V planeH_46 = default;
V bob_47 = default;
V GLOW_48 = default;
V hash_49 = default;
V rng_50 = default;
V steam_51 = default;
V spark_52 = default;
V NEV_53 = default;
V seatC_54 = default;
V backC_55 = default;
V throwP_56 = default;
V pitSofa_57 = default;
V POP_58 = default;
V kern_59 = default;
V heap_60 = default;
V plateF_61 = default;
V SPR_62 = default;
V sprinkles_63 = default;
V apple_64 = default;
V orange_65 = default;
V straw_66 = default;
V donut_67 = default;
V cupcake_68 = default;
V cookie_69 = default;
V arcPoly_70 = default;
V bucket_71 = default;
V holoFig_72 = default;
V ringH_73 = default;
V holo0_74 = default;
V VEL_75 = default;
V VELD_76 = default;
V IVORY_77 = default;
V MARB_78 = default;
V veins_79 = default;
V goldPost_80 = default;
V tuftGrid_81 = default;
V LED_DEFS_82 = default;
V ledFloor_83 = default;
V ledWall_84 = default;
V draw0_85 = default;
V SET2_86 = default;
V ROYAL_87 = default;
V ADD2_88 = default;
V BUMP_89 = default;
V edit1_90 = default;
V FOOD2_91 = default;
if (_self1.IsNullish) _self1 = GlobalV;
pitSofa_57 = Fn((V _self92, int _argc93, V S_99, V n_100, V fl_101, V met_102, V[] _rest94) => {
MC[] _mc197 = _mc;
double DK_106 = 0;
double R0_107 = 0;
double Rz_108 = 0;
double a0_109 = 0;
double a1_110 = 0;
double zc_111 = 0;
double aw_112 = 0;
double b0_113 = 0;
double b1_114 = 0;
V segs_115 = default;
V mid_116 = default;
double rs_117 = 0;
V nn_118 = default;
V L1_119 = default;
V L2_120 = default;
V by_103 = default;
V anim_104 = default;
V pad_105 = default;
if (_self92.IsNullish) _self92 = GlobalV;
by_103 = (_argc93 > 4 ? _rest94[0] : V.Undef);
anim_104 = (_argc93 > 5 ? _rest94[1] : V.Undef);
pad_105 = (_argc93 > 6 ? _rest94[2] : V.Undef);
DK_106 = 12D;
R0_107 = (34D + (ToNum(n_100) * 16D));
Rz_108 = (R0_107 * 0.75);
a0_109 = (PI_31 * 1.02);
a1_110 = (PI_31 * 1.98);
zc_111 = (R0_107 * 0.35);
aw_112 = 0.07;
b0_113 = (a0_109 + aw_112);
b1_114 = (a1_110 - aw_112);
segs_115 = Call(rep_39, V.Undef, n_100, FnTup((V _arrowThis128, int _argc121, V i_127, V _a124, V _a125, V _a126, V[] _rest122) => {
return new Tup(((V)((b0_113 + (((b1_114 - b0_113) * ToNum(i_127)) / ToNum(n_100))))), ((V)((b0_113 + (((b1_114 - b0_113) * ToNum(Add(i_127, ((V)(1D))))) / ToNum(n_100))))));
}, 1, "", true));
mid_116 = Fn((V _arrowThis136, int _argc129, V s_135, V _a132, V _a133, V _a134, V[] _rest130) => {
return ((V)((ToNum(Add(GetI(s_135, 0), GetI(s_135, 1))) / 2D)));
}, 1, "", true);
rs_117 = (((R0_107 - 13D) - 11D) - 18D);
nn_118 = Fn((V _arrowThis144, int _argc137, V a_143, V _a140, V _a141, V _a142, V[] _rest138) => {
return ((V)(Max(3D, Round((ToNum(a_143) / 0.1)))));
}, 1, "", true);
L1_119 = Fn((V _arrowThis152, int _argc145, V P_151, V _a148, V _a149, V _a150, V[] _rest146) => {
MC[] _mc165 = _mc;
IC[] _ic164 = _ic;
V o_153 = default;
o_153 = Arr();
if (!(Truthy(fl_101))) {
Call(rep_39, V.Undef, Add(n_100, ((V)(1D))), Fn((V _arrowThis161, int _argc154, V i_160, V _a157, V _a158, V _a159, V[] _rest155) => {
MC[] _mc163 = _mc;
double a_162 = 0;
a_162 = (a0_109 + (((a1_110 - a0_109) * ToNum(i_160)) / ToNum(n_100)));
PushC(o_153, ref _mc163[0], Call(cyl_14, V.Undef, ((V)((FdLibm.Cos(a_162) * (R0_107 - 22D)))), ((V)(0D)), ((V)((zc_111 + (FdLibm.Sin(a_162) * (Rz_108 - 22D))))), ((V)(2.6)), ((V)((ToNum(by_103) - 3D))), met_102, Call(mt_34, V.Undef, Lit(ref _sh[0], _ln[0], ((V)(8D))))));
return default;
}, 1, "", true));
}
InvokeC(o_153, "push", ref _mc165[1], Call(arcW_18, V.Undef, ((V)(0D)), ((V)((ToNum(by_103) - 3D))), ((V)(zc_111)), ((V)((R0_107 - 2D))), ((V)((Rz_108 - 2D))), ((V)(56D)), ((V)(3D)), ((V)(a0_109)), ((V)(a1_110)), met_102, Call(mt_34, V.Undef, Lit(ref _sh[1], _ln[1], ((V)(18D))))), Call(arcW_18, V.Undef, ((V)(0D)), by_103, ((V)(zc_111)), ((V)(R0_107)), ((V)(Rz_108)), ((V)(13D)), ((V)((DK_106 + 48D))), ((V)(b0_113)), ((V)(b1_114)), GetC(P_151, "a", ref _ic164[0]), Call(fb_37, V.Undef, Lit(ref _sh[2], _ln[2], ((V)(18D))))));
return o_153;
return default;
}, 1, "", true);
L2_120 = Fn((V _arrowThis173, int _argc166, V P_172, V _a169, V _a170, V _a171, V[] _rest167) => {
MC[] _mc188 = _mc;
return InvokeC(segs_115, "map", ref _mc188[2], Fn((V _arrowThis185, int _argc174, V _a176, V _a177, V _a178, V _a179, V[] _rest175) => {
IC[] _ic186 = _ic;
V s0_182 = default;
V s1_184 = default;
{ V _t180 = ListOf(_a176);
{ V _t181 = GetIdx(_t180, 0D);
s0_182 = _t181; }
{ V _t183 = GetIdx(_t180, 1D);
s1_184 = _t183; }
}
return Call(arcW_18, V.Undef, ((V)(0D)), Add(by_103, ((V)(DK_106))), ((V)(zc_111)), ((V)((R0_107 - 13D))), ((V)((Rz_108 - 13D))), ((V)(11D)), ((V)(42D)), Add(s0_182, ((V)(0.012))), ((V)((ToNum(s1_184) - 0.012))), GetC(P_172, "aL", ref _ic186[1]), Call(fb_37, V.Undef, Lit(ref _sh[3], _ln[3], ((V)(H187((ToNum(s1_184) - ToNum(s0_182))))))));
}, 1, "", true));
}, 1, "", true);
return Lit(ref _sh[11], _ln[11], ((V)(((R0_107 * 2D) + 10D))), ((V)((Rz_108 * 2D))), ((V)("sit")), InvokeC(segs_115, "map", ref _mc197[3], Fn((V _arrowThis196, int _argc189, V s_195, V _a192, V _a193, V _a194, V[] _rest190) => {
return Lit(ref _sh[4], _ln[4], ((V)((FdLibm.Cos(ToNum(Call(mid_116, V.Undef, s_195))) * rs_117))), ((V)((zc_111 + ((FdLibm.Sin(ToNum(Call(mid_116, V.Undef, s_195))) * rs_117) * 0.75)))), Add(Add(by_103, ((V)(DK_106))), ((V)(17D))));
}, 1, "", true)), anim_104, pad_105, Arr(Lit(ref _sh[5], _ln[5], ((V)(1D)), L1_119), Lit(ref _sh[6], _ln[6], ((V)(1D)), L2_120)), Fn((V _arrowThis205, int _argc198, V P_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc211 = _mc;
IC[] _ic210 = _ic;
V o_206 = default;
V fab_207 = default;
V fL_208 = default;
V fD_209 = default;
o_206 = Arr();
fab_207 = GetC(P_204, "a", ref _ic210[2]);
fL_208 = GetC(P_204, "aL", ref _ic210[3]);
fD_209 = GetC(P_204, "aD", ref _ic210[4]);
if (Truthy(fl_101)) {
PushC(o_206, ref _mc211[4], Call(cyl_14, V.Undef, ((V)(0D)), ((V)((ToNum(by_103) - 7D))), ((V)((zc_111 - (Rz_108 * 0.4)))), ((V)((R0_107 * 0.7))), ((V)(2D)), ((V)("#8fe8ff")), Call(em_25, V.Undef, Lit(ref _sh[7], _ln[7], ((V)((Rz_108 * 0.4))), ((V)(0.5)), ((V)(20D))))));
}
PushC(o_206, ref _mc211[5], Call(arcW_18, V.Undef, ((V)(0D)), by_103, ((V)(zc_111)), ((V)((R0_107 - 13D))), ((V)((Rz_108 - 13D))), ((V)(46D)), ((V)(DK_106)), ((V)(b0_113)), ((V)(b1_114)), fD_209, Call(fb_37, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(18D))))));
InvokeC(Arr(Arr(((V)(a0_109)), ((V)(b0_113))), Arr(((V)(b1_114)), ((V)(a1_110)))), "forEach", ref _mc211[7], Fn((V _arrowThis223, int _argc212, V _a214, V _a215, V _a216, V _a217, V[] _rest213) => {
MC[] _mc224 = _mc;
V s0_220 = default;
V s1_222 = default;
{ V _t218 = ListOf(_a214);
{ V _t219 = GetIdx(_t218, 0D);
s0_220 = _t219; }
{ V _t221 = GetIdx(_t218, 1D);
s1_222 = _t221; }
}
return PushC(o_206, ref _mc224[6], Call(arcW_18, V.Undef, ((V)(0D)), ((V)((ToNum(by_103) - 3D))), ((V)(zc_111)), ((V)(R0_107)), ((V)(Rz_108)), ((V)(59D)), ((V)((DK_106 + 34D))), s0_220, s1_222, fab_207, Call(fb_37, V.Undef, Lit(ref _sh[9], _ln[9], ((V)(2D))))));
}, 1, "", true));
InvokeC(segs_115, "forEach", ref _mc211[9], Fn((V _arrowThis237, int _argc225, V _a227, V i_231, V _a229, V _a230, V[] _rest226) => {
MC[] _mc239 = _mc;
double g_238 = 0;
V s0_234 = default;
V s1_236 = default;
{ V _t232 = ListOf(_a227);
{ V _t233 = GetIdx(_t232, 0D);
s0_234 = _t233; }
{ V _t235 = GetIdx(_t232, 1D);
s1_236 = _t235; }
}
g_238 = 0.012;
PushC(o_206, ref _mc239[8], Call(arcW_18, V.Undef, ((V)(0D)), Add(by_103, ((V)(DK_106))), ((V)(zc_111)), ((V)((R0_107 - 24D))), ((V)((Rz_108 - 24D))), ((V)(34D)), ((V)(15D)), Add(s0_234, ((V)(g_238))), ((V)((ToNum(s1_236) - g_238))), fL_208, Call(fb_37, V.Undef, Lit(ref _sh[10], _ln[10], ((V)(H187((ToNum(s1_236) - ToNum(s0_234)))))))));
return default;
}, 2, "", true));
InvokeC(Arr(GetI(segs_115, 0), GetIdx(segs_115, (ToNum(n_100) - 1D))), "forEach", ref _mc211[11], Fn((V _arrowThis248, int _argc240, V s_246, V i_247, V _a244, V _a245, V[] _rest241) => {
MC[] _mc254 = _mc;
IC[] _ic251 = _ic;
V a_249 = default;
double r_250 = 0;
a_249 = (Truthy(i_247) ? ((V)((ToNum(GetI(s_246, 1)) - 0.18))) : Add(GetI(s_246, 0), ((V)(0.18))));
r_250 = (R0_107 - 30D);
PushC(o_206, ref _mc254[10], Call(throwP_56, V.Undef, ((V)((FdLibm.Cos(ToNum(a_249)) * r_250))), Add(Add(by_103, ((V)(DK_106))), ((V)(13D))), ((V)(((zc_111 + ((FdLibm.Sin(ToNum(a_249)) * r_250) * 0.75)) + 4D))), ((V)(22D)), (Truthy(i_247) ? Call(shade_21, V.Undef, (GetC(P_204, "bL", ref _ic251[5]) is var _t252 && Truthy(_t252) ? _t252 : ((V)("#e9d9b0"))), ((V)(0.92))) : (GetC(P_204, "bL", ref _ic251[6]) is var _t253 && Truthy(_t253) ? _t253 : ((V)("#e9d9b0"))))));
return default;
}, 2, "", true));
return o_206;
return default;
}, 1, "build", true));
return default;
}, 7, "pitSofa", false);
ledFloor_83 = Fn((V _self255, int _argc256, V t_262, V _a259, V _a260, V _a261, V[] _rest257) => {
MC[] _mc313 = _mc;
IC[] _ic270 = _ic;
V FLT_263 = default;
V px_264 = default;
V P_265 = default;
V T_266 = default;
V quad_267 = default;
JsStrBuf s_268 = null;
V rope_269 = default;
if (_self255.IsNullish) _self255 = GlobalV;
FLT_263 = (!(!(Truthy(GetC(RD_8, "_FLAT", ref _ic270[7])))) ? V.True : V.False);
px_264 = FnTup((V _arrowThis279, int _argc271, V u_277, V v_278, V _a275, V _a276, V[] _rest272) => {
return (Truthy(FLT_263) ? new Tup(((V)((80D * ToNum(u_277)))), ((V)((56D * ToNum(v_278))))) : new Tup(((V)(((14D - (14D * ToNum(v_278))) + ((52D + (28D * ToNum(v_278))) * ToNum(u_277))))), ((V)((ToNum(v_278) * 56D)))));
}, 2, "", true);
P_265 = Fn((V _arrowThis288, int _argc280, V u_286, V v_287, V _a284, V _a285, V[] _rest281) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, CallT(px_264, V.Undef, u_286, v_287).Get(0))).S(" ").V(Call(f1_23, V.Undef, CallT(px_264, V.Undef, u_286, v_287).Get(1))).End()));
}, 2, "", true);
T_266 = ((V)((Truthy(FLT_263) ? "M0 0H80V56H0Z" : "M14 0H66L80 56H0Z")));
quad_267 = Fn((V _arrowThis299, int _argc289, V u0_295, V v0_296, V u1_297, V v1_298, V[] _rest290) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(P_265, V.Undef, u0_295, v0_296)).S("L").V(Call(P_265, V.Undef, u1_297, v0_296)).S("L").V(Call(P_265, V.Undef, u1_297, v1_298)).S("L").V(Call(P_265, V.Undef, u0_295, v1_298)).S("Z").End()));
}, 4, "", true);
s_268 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(LED_DEFS_82).S("<clipPath id=\"lfc\"><path d=\"").V(T_266).S("\"/></clipPath></defs><g clip-path=\"url(#lfc)\">").End());
rope_269 = Fn((V _arrowThis308, int _argc300, V w_306, V op_307, V _a304, V _a305, V[] _rest301) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M15 1H65L78.6 55.2H1.4Z\" fill=\"none\" stroke=\"").V(GetI(NE_26, 0)).S("\" stroke-width=\"").V(w_306).S("\" stroke-dasharray=\"2 2.6\" stroke-linejoin=\"round\" opacity=\"").V(op_307).S("\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(3D)))).V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-18.4")), ((V)(1.1)))).S("</path>").End()));
}, 2, "", true);
if (LeN(t_262, 2D)) {
if (SEqN(t_262, 2D)) {
{
double v_309 = 0;
v_309 = 0D;
while (true) {
if (!((v_309 < 5D))) break;
{
double u_311 = 0;
u_311 = 0D;
while (true) {
if (!((u_311 < 6D))) break;
if ((((u_311 + v_309) % 2D) == 0D)) {
s_268.S("<path d=\"").V(Call(quad_267, V.Undef, ((V)(((u_311 / 6D) + 0.012))), ((V)(((v_309 / 5D) + 0.02))), ((V)((((u_311 + 1D) / 6D) - 0.012))), ((V)((((v_309 + 1D) / 5D) - 0.02))))).S("\" fill=\"").V(GetIdx(NE_26, ((u_311 + v_309) % 6D))).S("\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;0.55;0")), ((V)(2.4)), ((V)((-ToNum(InvokeC(((V)(((u_311 + v_309) * 0.3))), "toFixed", ref _mc313[12], ((V)(2D))))))))).V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(4.2)), ((V)((-ToNum(InvokeC(((V)((u_311 * 0.5))), "toFixed", ref _mc313[13], ((V)(2D))))))))).S("</path>");
} else {
InvokeC(Arr(Arr(((V)(0.3)), ((V)(0.45)), ((V)(10D))), Arr(((V)(0.7)), ((V)(0.62)), ((V)(12D))), Arr(((V)(0.5)), ((V)(0.86)), ((V)(14D)))), "forEach", ref _mc313[14], Fn((V _arrowThis328, int _argc314, V _a316, V i_320, V _a318, V _a319, V[] _rest315) => {
Tup q_329 = default;
V u_323 = default;
V v_325 = default;
V r_327 = default;
{ V _t321 = ListOf(_a316);
{ V _t322 = GetIdx(_t321, 0D);
u_323 = _t322; }
{ V _t324 = GetIdx(_t321, 1D);
v_325 = _t324; }
{ V _t326 = GetIdx(_t321, 2D);
r_327 = _t326; }
}
q_329 = CallT(px_264, V.Undef, u_323, v_325);
s_268.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, q_329.Get(0))).S("\" cy=\"").V(Call(f1_23, V.Undef, q_329.Get(1))).S("\" rx=\"").V(r_327).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(r_327) * 0.42))))).S("\" fill=\"").V(GetIdx(NE_26, (ToNum(i_320) * 2D))).S("\" opacity=\"0.2\" filter=\"url(#lgp)\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(3D)), ((V)((-ToNum(i_320)))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.1;0.32;0.1")), ((V)(1.4)), ((V)(((-ToNum(i_320)) * 0.45))))).S("</ellipse>");
return default;
}, 2, "", true));
}
u_311++;
}
}
v_309++;
}
}
}
s_268.S("<g filter=\"url(#lgb)\">").V(Call(rope_269, V.Undef, ((V)(3D)), ((V)(0.7)))).S("</g>").V(Call(rope_269, V.Undef, ((V)(1.2)), ((V)(1D))));
} else {
V NEO_330 = default;
double nx_331 = 0;
double ny_332 = 0;
double gu_333 = 0;
double gv_334 = 0;
double lift_335 = 0;
V tile_336 = default;
JsStrBuf tl_337 = null;
JsStrBuf sh_338 = null;
JsStrBuf ov_339 = null;
NEO_330 = Arr(((V)("#ff3fb4")), ((V)("#a64dff")), ((V)("#3f8cff")), ((V)("#2fe0ff")), ((V)("#3fff9a")), ((V)("#ffe23f")), ((V)("#ff8a2f")));
nx_331 = (SEqN(t_262, 3D) ? 5D : (SEqN(t_262, 4D) ? 8D : 10D));
ny_332 = (SEqN(t_262, 3D) ? 4D : (SEqN(t_262, 4D) ? 6D : 7D));
gu_333 = ((SEqN(t_262, 3D) ? 0.16 : 0.09) / nx_331);
gv_334 = ((SEqN(t_262, 3D) ? 0.18 : 0.1) / ny_332);
s_268.S("<defs><filter id=\"lfn\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.2\"/></filter><linearGradient id=\"lf0\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0d0d10\"/><stop offset=\"1\" stop-color=\"#050506\"/></linearGradient>").S("<linearGradient id=\"lfs\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"").V(T_266).S("\" fill=\"url(#lf0)\"/>");
lift_335 = (SEqN(t_262, 5D) ? 1.1 : 0D);
tile_336 = Fn((V _arrowThis349, int _argc340, V i_346, V j_347, V dy_348, V _a345, V[] _rest341) => {
MC[] _mc364 = _mc;
double a_350 = 0;
double b_351 = 0;
double c_352 = 0;
double d_353 = 0;
a_350 = ((ToNum(i_346) / nx_331) + gu_333);
b_351 = ((ToNum(j_347) / ny_332) + gv_334);
c_352 = ((ToNum(Add(i_346, ((V)(1D)))) / nx_331) - gu_333);
d_353 = ((ToNum(Add(j_347, ((V)(1D)))) / ny_332) - gv_334);
return (Truthy(dy_348) ? InvokeC(Call(quad_267, V.Undef, ((V)(a_350)), ((V)(b_351)), ((V)(c_352)), ((V)(d_353))), "replace", ref _mc364[15], NewRegExp(RX0, "(-?[\\d.]+) (-?[\\d.]+)", "g"), Fn((V _arrowThis363, int _argc354, V m_360, V x_361, V y_362, V _a359, V[] _rest355) => {
return ((V)(JsStrBuf.Begin().V(x_361).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(y_362) - ToNum(dy_348)))))).End()));
}, 3, "", true)) : Call(quad_267, V.Undef, ((V)(a_350)), ((V)(b_351)), ((V)(c_352)), ((V)(d_353))));
return default;
}, 3, "", true);
tl_337 = JsStrBuf.Local("");
sh_338 = JsStrBuf.Local("");
ov_339 = JsStrBuf.Local("");
{
double j_365 = 0;
j_365 = 0D;
while (true) {
if (!((j_365 < ny_332))) break;
{
double i_367 = 0;
i_367 = 0D;
while (true) {
if (!((i_367 < nx_331))) break;
double k_369 = 0;
V seq_370 = default;
double b_371 = 0;
k_369 = ((i_367 + (j_365 * 2D)) % ToNum(GetLen(NEO_330)));
seq_370 = InvokeC(InvokeC(Call(rep_39, V.Undef, GetLen(NEO_330), Fn((V _arrowThis379, int _argc372, V m_378, V _a375, V _a376, V _a377, V[] _rest373) => {
return GetIdx(NEO_330, (ToNum(Add(((V)(k_369)), m_378)) % ToNum(GetLen(NEO_330))));
}, 1, "", true)), "concat", ref _mc313[16], GetIdx(NEO_330, k_369)), "join", ref _mc313[17], ((V)(";")));
b_371 = (-ToNum(InvokeC(((V)(((i_367 + j_365) * 0.18))), "toFixed", ref _mc313[18], ((V)(2D)))));
tl_337.S("<path d=\"").V(Call(tile_336, V.Undef, ((V)(i_367)), ((V)(j_365)), ((V)(lift_335)))).S("\" fill=\"").V(GetIdx(NEO_330, k_369)).S("\">").V(Call(an_40, V.Undef, ((V)("fill")), seq_370, ((V)(5.6)), ((V)(b_371)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.4)), InvokeC(((V)((b_371 * 0.5))), "toFixed", ref _mc313[19], ((V)(2D))))).S("</path>");
if (SEqN(t_262, 3D)) {
double a_380 = 0;
double bb_381 = 0;
double c_382 = 0;
double d_383 = 0;
double ia_384 = 0;
double ib_385 = 0;
double ic_386 = 0;
double id_387 = 0;
a_380 = ((i_367 / nx_331) + gu_333);
bb_381 = ((j_365 / ny_332) + gv_334);
c_382 = (((i_367 + 1D) / nx_331) - gu_333);
d_383 = (((j_365 + 1D) / ny_332) - gv_334);
ia_384 = (a_380 + (0.18 / nx_331));
ib_385 = (bb_381 + (0.18 / ny_332));
ic_386 = (c_382 - (0.18 / nx_331));
id_387 = (d_383 - (0.18 / ny_332));
ov_339.S("<path d=\"").V(Call(quad_267, V.Undef, ((V)(a_380)), ((V)(bb_381)), ((V)(c_382)), ((V)(d_383)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.45\" opacity=\"0.45\"/><path d=\"").V(Call(quad_267, V.Undef, ((V)(ia_384)), ((V)(ib_385)), ((V)(ic_386)), ((V)(id_387)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.25\"/>").S("<path d=\"M").V(Call(P_265, V.Undef, ((V)(a_380)), ((V)(bb_381)))).S("L").V(Call(P_265, V.Undef, ((V)((a_380 + ((c_382 - a_380) * 0.55)))), ((V)(bb_381)))).S("L").V(Call(P_265, V.Undef, ((V)(a_380)), ((V)((bb_381 + ((d_383 - bb_381) * 0.6)))))).S("Z\" fill=\"#ffffff\" opacity=\"0.16\"/>");
}
if (SEqN(t_262, 5D)) {
sh_338.S("<path d=\"").V(Call(tile_336, V.Undef, ((V)(i_367)), ((V)(j_365)), ((V)(0D)))).S("\" fill=\"#000000\" opacity=\"0.85\"/>");
}
i_367++;
}
}
j_365++;
}
}
if (SEqN(t_262, 3D)) {
{
double i_388 = 0;
i_388 = 0D;
while (true) {
if (!((i_388 <= nx_331))) break;
s_268.S("<path d=\"M").V(Call(P_265, V.Undef, ((V)((i_388 / nx_331))), ((V)(0D)))).S("L").V(Call(P_265, V.Undef, ((V)((i_388 / nx_331))), ((V)(1D)))).S("\" stroke=\"#b8bcc4\" stroke-width=\"0.9\"/>");
i_388++;
}
}
{
double j_390 = 0;
j_390 = 0D;
while (true) {
if (!((j_390 <= ny_332))) break;
s_268.S("<path d=\"M").V(Call(P_265, V.Undef, ((V)(0D)), ((V)((j_390 / ny_332))))).S("L").V(Call(P_265, V.Undef, ((V)(1D)), ((V)((j_390 / ny_332))))).S("\" stroke=\"#b8bcc4\" stroke-width=\"0.9\"/>");
j_390++;
}
}
}
if (SEqN(t_262, 4D)) {
double N_392 = 0;
N_392 = 3D;
{
double i_393 = 0;
i_393 = 1D;
while (true) {
if (!((i_393 < (nx_331 * N_392)))) break;
if (NumTruthy((i_393 % N_392))) {
ov_339.S("<path d=\"M").V(Call(P_265, V.Undef, ((V)((i_393 / (nx_331 * N_392)))), ((V)(0D)))).S("L").V(Call(P_265, V.Undef, ((V)((i_393 / (nx_331 * N_392)))), ((V)(1D)))).S("\" stroke=\"#000000\" stroke-width=\"0.28\" opacity=\"0.6\"/>");
}
i_393++;
}
}
{
double j_395 = 0;
j_395 = 1D;
while (true) {
if (!((j_395 < (ny_332 * N_392)))) break;
if (NumTruthy((j_395 % N_392))) {
ov_339.S("<path d=\"M").V(Call(P_265, V.Undef, ((V)(0D)), ((V)((j_395 / (ny_332 * N_392)))))).S("L").V(Call(P_265, V.Undef, ((V)(1D)), ((V)((j_395 / (ny_332 * N_392)))))).S("\" stroke=\"#000000\" stroke-width=\"0.28\" opacity=\"0.6\"/>");
}
j_395++;
}
}
}
if (SEqN(t_262, 5D)) {
{
double i_397 = 0;
i_397 = 0D;
while (true) {
if (!((i_397 <= nx_331))) break;
s_268.S("<path d=\"M").V(Call(P_265, V.Undef, ((V)((i_397 / nx_331))), ((V)(0D)))).S("L").V(Call(P_265, V.Undef, ((V)((i_397 / nx_331))), ((V)(1D)))).S("\" stroke=\"#3a3d48\" stroke-width=\"0.35\"/>");
i_397++;
}
}
{
double j_399 = 0;
j_399 = 0D;
while (true) {
if (!((j_399 <= ny_332))) break;
s_268.S("<path d=\"M").V(Call(P_265, V.Undef, ((V)(0D)), ((V)((j_399 / ny_332))))).S("L").V(Call(P_265, V.Undef, ((V)(1D)), ((V)((j_399 / ny_332))))).S("\" stroke=\"#3a3d48\" stroke-width=\"0.35\"/>");
j_399++;
}
}
ov_339.S("<g opacity=\"0.5\">").V(InvokeC(((V)(tl_337.Str)), "replace", ref _mc313[20], NewRegExp(RX1, "fill=\"#", "g"), ((V)("stroke-width=\"0.3\" stroke=\"#ffffff\" fill-opacity=\"0\" data-f=\"#")))).S("</g>");
}
s_268.S(sh_338.Str).S("<g filter=\"url(#lfn)\" opacity=\"0.5\">").S(tl_337.Str).S("</g>").S(tl_337.Str).S(ov_339.Str).S((Truthy(FLT_263) ? "" : JsStrBuf.Begin().S("<path d=\"").V(T_266).S("\" fill=\"url(#lfs)\"/><path d=\"").V(T_266).S("\" fill=\"none\" stroke=\"#000000\" stroke-width=\"0.35\"/>").End()));
}
return ((V)(string.Concat(s_268.Str, "</g>")));
return default;
}, 1, "ledFloor", false);
ledWall_84 = Fn((V _self401, int _argc402, V t_408, V _a405, V _a406, V _a407, V[] _rest403) => {
MC[] _mc439 = _mc;
JsStrBuf s_409 = null;
if (_self401.IsNullish) _self401 = GlobalV;
s_409 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(LED_DEFS_82).S("<clipPath id=\"lwc\"><rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" rx=\"4\"/></clipPath></defs><g clip-path=\"url(#lwc)\">").End());
if (SEqN(t_408, 1D)) {
InvokeC(Arr(Arr(((V)(4D)), ((V)(4D))), Arr(((V)(16D)), ((V)(3.4)))), "forEach", ref _mc439[23], Fn((V _arrowThis422, int _argc410, V _a412, V k_416, V _a414, V _a415, V[] _rest411) => {
JsStrBuf d_423 = null;
V y0_419 = default;
V sag_421 = default;
{ V _t417 = ListOf(_a412);
{ V _t418 = GetIdx(_t417, 0D);
y0_419 = _t418; }
{ V _t420 = GetIdx(_t417, 1D);
sag_421 = _t420; }
}
d_423 = JsStrBuf.Local(JsStrBuf.Begin().S("M0 ").V(y0_419).End());
{
double x_424 = 0;
x_424 = 0D;
while (true) {
if (!((x_424 <= 80D))) break;
d_423.S("L").N(x_424).S(" ").V(Call(f1_23, V.Undef, Add(y0_419, ((V)((ToNum(sag_421) * System.Math.Abs(FdLibm.Sin(((PI_31 * x_424) / 40D)))))))));
x_424 = (x_424 + 2D);
}
}
s_409.S("<path d=\"").S(d_423.Str).S("\" fill=\"none\" stroke=\"#2c2d31\" stroke-width=\"0.5\"/>");
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis433, int _argc426, V i_432, V _a429, V _a430, V _a431, V[] _rest427) => {
MC[] _mc438 = _mc;
double x_434 = 0;
V y_435 = default;
V c_436 = default;
double b_437 = 0;
x_434 = (2.8 + (ToNum(i_432) * 5.6));
y_435 = Add(Add(y0_419, ((V)((ToNum(sag_421) * System.Math.Abs(FdLibm.Sin(((PI_31 * x_434) / 40D))))))), ((V)(1.4)));
c_436 = GetIdx(NE_26, (ToNum(Add(i_432, ((V)((ToNum(k_416) * 3D))))) % 6D));
b_437 = ((-(((ToNum(i_432) * 7D) + (ToNum(k_416) * 3D)) % 10D)) * 0.18);
s_409.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_434)))).S("\" cy=\"").V(Call(f1_23, V.Undef, y_435)).S("\" r=\"3.2\" fill=\"").V(c_436).S("\" filter=\"url(#lgb)\" opacity=\"0.6\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.15;0.8;0.15")), ((V)(1.8)), InvokeC(((V)(b_437)), "toFixed", ref _mc438[21], ((V)(2D))))).S("</circle><circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_434)))).S("\" cy=\"").V(Call(f1_23, V.Undef, y_435)).S("\" r=\"1.2\" fill=\"").V(c_436).S("\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.4;1;0.4")), ((V)(1.8)), InvokeC(((V)(b_437)), "toFixed", ref _mc438[22], ((V)(2D))))).S("</circle>");
return default;
}, 1, "", true));
return default;
}, 2, "", true));
} else {
if (SEqN(t_408, 2D)) {
s_409.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" fill=\"").V(GetI(NE_26, 0)).S("\" opacity=\"0.12\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(5D)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.06;0.18;0.06")), ((V)(1.6)))).S("</rect>");
InvokeC(Arr(((V)(2D)), ((V)(54D))), "forEach", ref _mc439[24], Fn((V _arrowThis448, int _argc440, V y_446, V i_447, V _a444, V _a445, V[] _rest441) => {
return ((V)(s_409.S("<path d=\"M0 ").V(y_446).S("H80\" stroke=\"").V(GetK(NE_26, i_447)).S("\" stroke-width=\"5\" filter=\"url(#lgb)\" opacity=\"0.7\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(3D)), ((V)(((-ToNum(i_447)) * 1.5))))).S("</path><path d=\"M0 ").V(y_446).S("H80\" stroke=\"#ffffff\" stroke-width=\"1.2\" stroke-dasharray=\"1.6 1.4\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-6")), ((V)(0.6)))).S("</path>").Str));
}, 2, "", true));
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis456, int _argc449, V i_455, V _a452, V _a453, V _a454, V[] _rest450) => {
MC[] _mc457 = _mc;
return ((V)(s_409.S("<circle cx=\"").N((6D + (ToNum(i_455) * 7.6))).S("\" cy=\"").N((NumTruthy((ToNum(i_455) % 2D)) ? 22D : 38D)).S("\" r=\"0.9\" fill=\"").V(GetIdx(NE_26, (ToNum(i_455) % 6D))).S("\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)(1.2)), InvokeC(((V)(((-ToNum(i_455)) * 0.23))), "toFixed", ref _mc457[25], ((V)(2D))))).S("</circle>").Str));
}, 1, "", true));
} else {
if (SEqN(t_408, 3D)) {
InvokeC(Arr(Arr(((V)(14D)), ((V)("#ff6ad5"))), Arr(((V)(44D)), ((V)("#4fe0d0")))), "forEach", ref _mc439[26], Fn((V _arrowThis470, int _argc458, V _a460, V i_464, V _a462, V _a463, V[] _rest459) => {
V y_467 = default;
V c_469 = default;
{ V _t465 = ListOf(_a460);
{ V _t466 = GetIdx(_t465, 0D);
y_467 = _t466; }
{ V _t468 = GetIdx(_t465, 1D);
c_469 = _t468; }
}
return ((V)(s_409.S("<path d=\"M0 ").V(y_467).S("H80\" stroke=\"").V(c_469).S("\" stroke-width=\"5\" filter=\"url(#lgb)\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.5;1;0.2;1")), ((V)(2.6)), ((V)(((-ToNum(i_464)) * 0.7))), ((V)("0;0.3;0.5;0.8;0.84;1")))).V(Call(an_40, V.Undef, ((V)("stroke")), ((V)((Truthy(i_464) ? "#4fe0d0;#6ac8ff;#a6f06a;#4fe0d0" : "#ff6ad5;#b48cff;#ff9d4a;#ff6ad5"))), ((V)(5D)))).S("</path>").Str));
}, 2, "", true));
s_409.S("<path d=\"M2 29Q12 21 22 29T42 29T62 29T82 29\" fill=\"none\" stroke=\"#ffd66b\" stroke-width=\"4\" filter=\"url(#lgb)\" opacity=\"0.8\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(4D)))).S("</path><path d=\"M2 29Q12 21 22 29T42 29T62 29T82 29\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-dasharray=\"6 4\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;-20")), ((V)(1D)))).S("</path>");
} else {
V R_471 = default;
double @base_472 = 0;
double hi_473 = 0;
double nc_474 = 0;
R_471 = Call(rng_50, V.Undef, ((V)(JsStrBuf.Begin().S("eq").V(t_408).End())));
@base_472 = (SEqN(t_408, 5D) ? 54D : 52D);
hi_473 = (SEqN(t_408, 5D) ? 24D : 40D);
nc_474 = 16D;
if (SEqN(t_408, 5D)) {
s_409.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" fill=\"#120e24\"/><g filter=\"url(#lgp)\" opacity=\"0.8\">");
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis482, int _argc475, V i_481, V _a478, V _a479, V _a480, V[] _rest476) => {
V cx_483 = default;
V cy_484 = default;
V r_485 = default;
cx_483 = GetK(Arr(((V)(16D)), ((V)(40D)), ((V)(64D)), ((V)(28D)), ((V)(54D))), i_481);
cy_484 = GetK(Arr(((V)(18D)), ((V)(30D)), ((V)(16D)), ((V)(40D)), ((V)(42D))), i_481);
r_485 = GetK(Arr(((V)(16D)), ((V)(18D)), ((V)(14D)), ((V)(13D)), ((V)(15D))), i_481);
s_409.S("<circle cx=\"").V(cx_483).S("\" cy=\"").V(cy_484).S("\" r=\"").V(r_485).S("\" fill=\"").V(GetK(NE_26, i_481)).S("\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(5D)), ((V)((-ToNum(i_481)))))).V(Call(an_40, V.Undef, ((V)("cx")), ((V)(JsStrBuf.Begin().V(cx_483).S(";").V(Add(cx_483, ((V)((NumTruthy((ToNum(i_481) % 2D)) ? 10D : (-10D)))))).S(";").V(cx_483).End())), ((V)((4D + (ToNum(i_481) * 0.6)))))).V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(cy_484).S(";").V(Add(cy_484, ((V)((NumTruthy((ToNum(i_481) % 2D)) ? (-6D) : 6D))))).S(";").V(cy_484).End())), ((V)((3.4 + (ToNum(i_481) * 0.5)))))).S("</circle>");
return default;
}, 1, "", true));
s_409.S("</g>");
s_409.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"3\" fill=\"#ffffff\" opacity=\"0.35\">").V(Call(an_40, V.Undef, ((V)("y")), ((V)("-3;56")), ((V)(2.6)))).S("</rect>");
} else {
s_409.S("<rect x=\"2\" y=\"6\" width=\"76\" height=\"48\" rx=\"2\" fill=\"#0a0b10\" opacity=\"0.72\"/>");
}
Call(rep_39, V.Undef, ((V)(nc_474)), Fn((V _arrowThis493, int _argc486, V i_492, V _a489, V _a490, V _a491, V[] _rest487) => {
MC[] _mc503 = _mc;
double x_494 = 0;
V hs_495 = default;
x_494 = (3D + (ToNum(i_492) * 4.6));
hs_495 = Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis502, int _argc496, V _a498, V _a499, V _a500, V _a501, V[] _rest497) => {
return Call(f1_23, V.Undef, ((V)((4D + (ToNum(Call(R_471, V.Undef)) * hi_473)))));
}, 0, "", true));
PushC(hs_495, ref _mc503[27], GetI(hs_495, 0));
s_409.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(x_494)))).S("\" width=\"3.6\" fill=\"").V(GetIdx(NE_26, (ToNum(i_492) % 6D))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((@base_472 - ToNum(GetI(hs_495, 0))))))).S("\" height=\"").V(GetI(hs_495, 0)).S("\">").V(Call(an_40, V.Undef, ((V)("height")), InvokeC(hs_495, "join", ref _mc503[28], ((V)(";"))), ((V)((1.8 + ((ToNum(i_492) % 3D) * 0.2)))))).V(Call(an_40, V.Undef, ((V)("y")), InvokeC(InvokeC(hs_495, "map", ref _mc503[29], Fn((V _arrowThis511, int _argc504, V h_510, V _a507, V _a508, V _a509, V[] _rest505) => {
return Call(f1_23, V.Undef, ((V)((@base_472 - ToNum(h_510)))));
}, 1, "", true)), "join", ref _mc503[30], ((V)(";"))), ((V)((1.8 + ((ToNum(i_492) % 3D) * 0.2)))))).V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(6D)), ((V)(((-ToNum(i_492)) * 0.3))))).S("</rect>");
return default;
}, 1, "", true));
s_409.S("<g opacity=\"0.6\">").V(InvokeC(Call(rep_39, V.Undef, ((V)((System.Math.Ceiling((hi_473 / 3D)) + 2D))), Fn((V _arrowThis519, int _argc512, V j_518, V _a515, V _a516, V _a517, V[] _rest513) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"0\" y=\"").V(Call(f1_23, V.Undef, ((V)(((@base_472 - (3D * ToNum(j_518))) - 0.7))))).S("\" width=\"80\" height=\"0.7\" fill=\"#0a0b10\"/>").End()));
}, 1, "", true)), "join", ref _mc439[31], ((V)("")))).V(InvokeC(Call(rep_39, V.Undef, ((V)(nc_474)), Fn((V _arrowThis527, int _argc520, V i_526, V _a523, V _a524, V _a525, V[] _rest521) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((3D + (ToNum(i_526) * 4.6)) + 3.6))))).S("\" y=\"0\" width=\"1\" height=\"56\" fill=\"#0a0b10\"/>").End()));
}, 1, "", true)), "join", ref _mc439[32], ((V)("")))).S("</g>");
if (SEqN(t_408, 4D)) {
s_409.S("<rect x=\"0\" y=\"0\" width=\"80\" height=\"56\" fill=\"url(#lws)\"/><defs><linearGradient id=\"lws\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.35\"/><stop offset=\"0.7\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-1 -1;1 1\" dur=\"3s\" repeatCount=\"indefinite\"/></linearGradient></defs>");
}
}
}
}
return ((V)(string.Concat(s_409.Str, "</g>")));
return default;
}, 1, "ledWall", false);
RD_8 = GetC(GV("window", ref _ic528[8]), "RenoDraw", ref _ic528[9]);
X_9 = GetC(GV("window", ref _ic528[10]), "House3D", ref _ic528[11]);
if (!(Truthy((((RD_8 is var _t529 && !Truthy(_t529) ? _t529 : GetC(RD_8, "PLUS", ref _ic528[12])) is var _t530 && !Truthy(_t530) ? _t530 : X_9) is var _t531 && !Truthy(_t531) ? _t531 : GetC(X_9, "K", ref _ic528[13]))))) {
Call(GV("setTimeout", ref _ic528[14]), V.Undef, boot_532.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS2", ref _ic528[15]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic528[16]);
{ V _t533 = K_10;
if (_t533.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t533));
{ V _t534 = Get(_t533, "solid");
solid_11 = _t534; }
{ V _t535 = Get(_t533, "box");
box_12 = _t535; }
{ V _t536 = Get(_t533, "cush");
cush_13 = _t536; }
{ V _t537 = Get(_t533, "cyl");
cyl_14 = _t537; }
{ V _t538 = Get(_t533, "ball");
ball_15 = _t538; }
{ V _t539 = Get(_t533, "slab");
slab_16 = _t539; }
{ V _t540 = Get(_t533, "slabX");
slabX_17 = _t540; }
{ V _t541 = Get(_t533, "arcW");
arcW_18 = _t541; }
{ V _t542 = Get(_t533, "disc");
disc_19 = _t542; }
{ V _t543 = Get(_t533, "pillowZ");
pillowZ_20 = _t543; }
{ V _t544 = Get(_t533, "shade");
shade_21 = _t544; }
{ V _t545 = Get(_t533, "mix");
mix_22 = _t545; }
{ V _t546 = Get(_t533, "f1");
f1_23 = _t546; } }
N_24 = GetC(RD_8, "N", ref _ic528[17]);
em_25 = GetC(GetC(RD_8, "H", ref _ic528[18]), "em", ref _ic528[19]);
NE_26 = GetC(K_10, "NEON", ref _ic528[20]);
GOLD_27 = ((V)("#e2b14a"));
CH_28 = ((V)("#d5dde2"));
WH_29 = ((V)("#ffffff"));
GL_30 = ((V)("#cfe8f2"));
PI_31 = System.Math.PI;
IRON_32 = ((V)("#3b3c40"));
metal_33 = Fn((V _arrowThis554, int _argc547, V k_553, V _a550, V _a551, V _a552, V[] _rest548) => {
return (SEqS(k_553, "royal") ? GOLD_27 : (SEqS(k_553, "candy") ? ((V)("#e9ecef")) : (SEqS(k_553, "junk") ? ((V)("#7d7f84")) : (SEqS(k_553, "mod") ? ((V)("#2c2d31")) : (SEqS(k_553, "retro") ? CH_28 : IRON_32)))));
}, 1, "", true);
mt_34 = Fn((V _arrowThis562, int _argc555, V o_561, V _a558, V _a559, V _a560, V[] _rest556) => {
return Object_assign(Lit(ref _sh[12], _ln[12], ((V)("metal"))), (o_561 is var _t563 && Truthy(_t563) ? _t563 : NewObj(0).V));
}, 1, "", true);
wd_35 = Fn((V _arrowThis571, int _argc564, V o_570, V _a567, V _a568, V _a569, V[] _rest565) => {
return Object_assign(Lit(ref _sh[13], _ln[13], ((V)("wood"))), (o_570 is var _t572 && Truthy(_t572) ? _t572 : NewObj(0).V));
}, 1, "", true);
cer_36 = Fn((V _arrowThis580, int _argc573, V o_579, V _a576, V _a577, V _a578, V[] _rest574) => {
return Object_assign(Lit(ref _sh[14], _ln[14], ((V)("cer"))), (o_579 is var _t581 && Truthy(_t581) ? _t581 : NewObj(0).V));
}, 1, "", true);
fb_37 = Fn((V _arrowThis589, int _argc582, V o_588, V _a585, V _a586, V _a587, V[] _rest583) => {
return Object_assign(Lit(ref _sh[15], _ln[15], ((V)("fab")), ((V)(1D))), (o_588 is var _t590 && Truthy(_t590) ? _t590 : NewObj(0).V));
}, 1, "", true);
pt_38 = Fn((V _arrowThis598, int _argc591, V o_597, V _a594, V _a595, V _a596, V[] _rest592) => {
return Object_assign(Lit(ref _sh[16], _ln[16], ((V)("paint"))), (o_597 is var _t599 && Truthy(_t599) ? _t599 : NewObj(0).V));
}, 1, "", true);
rep_39 = Fn((V _arrowThis608, int _argc600, V n_606, V f_607, V _a604, V _a605, V[] _rest601) => {
return Array_from(Lit(ref _sh[17], _ln[17], n_606), Fn((V _arrowThis617, int _argc609, V __615, V i_616, V _a613, V _a614, V[] _rest610) => {
return Call(f_607, V.Undef, i_616);
}, 2, "", true));
}, 2, "", true);
an_40 = Fn((V _arrowThis629, int _argc618, V a_624, V v_625, V d_626, V b_627, V[] _rest619) => {
V kt_628 = default;
kt_628 = (_argc618 > 4 ? _rest619[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_624).S("\" values=\"").V(v_625).S("\" dur=\"").V(d_626).S("s\"").S((Truthy(kt_628) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kt_628).S("\"").End() : "")).S((Truthy(b_627) ? JsStrBuf.Begin().S(" begin=\"").V(b_627).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
at_41 = Fn((V _arrowThis641, int _argc630, V t_636, V v_637, V d_638, V b_639, V[] _rest631) => {
V kt_640 = default;
kt_640 = (_argc630 > 4 ? _rest631[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_636).S("\" values=\"").V(v_637).S("\" dur=\"").V(d_638).S("s\"").S((Truthy(kt_640) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kt_640).S("\"").End() : "")).S((Truthy(b_639) ? JsStrBuf.Begin().S(" begin=\"").V(b_639).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
P2_42 = Fn((V _arrowThis649, int _argc642, V q_648, V _a645, V _a646, V _a647, V[] _rest643) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_648, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_648, 1))).End()));
}, 1, "", true);
n4_43 = Fn((V _arrowThis657, int _argc650, V v_656, V _a653, V _a654, V _a655, V[] _rest651) => {
return ((V)((Round((ToNum(v_656) * 10000D)) / 10000D)));
}, 1, "", true);
mtx_44 = Fn((V _arrowThis667, int _argc658, V o_664, V a_665, V b_666, V _a663, V[] _rest659) => {
MC[] _mc668 = _mc;
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetI(a_665, 0)) - ToNum(GetI(o_664, 0))))), ((V)((ToNum(GetI(a_665, 1)) - ToNum(GetI(o_664, 1))))), ((V)((ToNum(GetI(b_666, 0)) - ToNum(GetI(o_664, 0))))), ((V)((ToNum(GetI(b_666, 1)) - ToNum(GetI(o_664, 1))))), GetI(o_664, 0), GetI(o_664, 1)), "map", ref _mc668[33], n4_43), "join", ref _mc668[34], ((V)(" ")))).S(")").End()));
}, 3, "", true);
plane_45 = Fn((V _arrowThis678, int _argc669, V p_675, V z_676, V y_677, V _a674, V[] _rest670) => {
return Call(mtx_44, V.Undef, Call(p_675, V.Undef, ((V)(0D)), y_677, z_676), Call(p_675, V.Undef, ((V)(1D)), y_677, z_676), Call(p_675, V.Undef, ((V)(0D)), ((V)((ToNum(y_677) - 1D))), z_676));
}, 3, "", true);
planeH_46 = Fn((V _arrowThis687, int _argc679, V p_685, V y_686, V _a683, V _a684, V[] _rest680) => {
return Call(mtx_44, V.Undef, Call(p_685, V.Undef, ((V)(0D)), y_686, ((V)(0D))), Call(p_685, V.Undef, ((V)(1D)), y_686, ((V)(0D))), Call(p_685, V.Undef, ((V)(0D)), y_686, ((V)(1D))));
}, 2, "", true);
bob_47 = Fn((V _arrowThis696, int _argc688, V a_694, V d_695, V _a692, V _a693, V[] _rest689) => {
return Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").N((-ToNum(a_694))).S(";0 0").End())), d_695);
}, 2, "", true);
GLOW_48 = ((V)("<filter id=\"gw2\" x=\"-40%\" y=\"-80%\" width=\"180%\" height=\"260%\"><feGaussianBlur stdDeviation=\"1.6\" result=\"b\"/><feMerge><feMergeNode in=\"b\"/><feMergeNode in=\"SourceGraphic\"/></feMerge></filter>"));
hash_49 = Fn((V _arrowThis704, int _argc697, V s_703, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc708 = _mc;
double h_705 = 0;
h_705 = 7D;
{
foreach (V _k706 in new JsIter(((V)(ToStrS(s_703))))) {
V ch_707 = default;
ch_707 = _k706;
h_705 = ((double)(ToInt32(ToNum(Add(((V)((h_705 * 31D))), InvokeC(ch_707, "charCodeAt", ref _mc708[35], ((V)(0D)))))) | ToInt32(0D)));
}
}
return ((V)(System.Math.Abs(h_705)));
return default;
}, 1, "", true);
rng_50 = Fn((V _arrowThis716, int _argc709, V s_715, V _a712, V _a713, V _a714, V[] _rest710) => {
V h_717 = default;
h_717 = (Call(hash_49, V.Undef, s_715) is var _t718 && Truthy(_t718) ? _t718 : ((V)(1D)));
return Fn((V _arrowThis725, int _argc719, V _a721, V _a722, V _a723, V _a724, V[] _rest720) => {
h_717 = ((V)(((double)(ToInt32(((ToNum(h_717) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_717)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
steam_51 = Fn((V _arrowThis739, int _argc726, V c_732, V x_733, V y_734, V z_735, V[] _rest727) => {
MC[] _mc742 = _mc;
IC[] _ic743 = _ic;
V q_740 = default;
JsStrBuf o_741 = null;
V s_736 = default;
V n_737 = default;
V col_738 = default;
s_736 = (_argc726 > 4 ? _rest727[0] : V.Undef);
n_737 = (_argc726 > 5 ? _rest727[1] : V.Undef);
col_738 = (_argc726 > 6 ? _rest727[2] : V.Undef);
q_740 = InvokeC(c_732, "p", ref _mc742[36], x_733, y_734, z_735);
o_741 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_740)).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_732, "k", ref _ic743[21])) * ToNum((s_736 is var _t744 && Truthy(_t744) ? _t744 : ((V)(1D))))))))).S(")\">").End());
{
double i_745 = 0;
i_745 = 0D;
while (true) {
if (!(Lt(((V)(i_745)), (n_737 is var _t747 && Truthy(_t747) ? _t747 : ((V)(3D)))))) break;
double dx_748 = 0;
dx_748 = ((i_745 - ((ToNum((n_737 is var _t749 && Truthy(_t749) ? _t749 : ((V)(3D)))) - 1D) / 2D)) * 4D);
o_741.S("<path d=\"M").N(dx_748).S(" 0q-3 -5 0 -10t0 -10\" fill=\"none\" stroke=\"").V((col_738 is var _t750 && Truthy(_t750) ? _t750 : ((V)("#ffffff")))).S("\" stroke-width=\"1.5\" stroke-linecap=\"round\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;0.8;0")), ((V)(2.4)), ((V)(((-i_745) * 0.8))))).V(Call(at_41, V.Undef, ((V)("translate")), ((V)("0 0;0 -9")), ((V)(2.4)), ((V)(((-i_745) * 0.8))))).S("</path>");
i_745++;
}
}
return ((V)(string.Concat(o_741.Str, "</g>")));
return default;
}, 7, "", true);
spark_52 = Fn((V _arrowThis765, int _argc751, V c_757, V x_758, V y_759, V z_760, V[] _rest752) => {
MC[] _mc766 = _mc;
IC[] _ic767 = _ic;
V s_761 = default;
V b_762 = default;
V col_763 = default;
V d_764 = default;
s_761 = (_argc751 > 4 ? _rest752[0] : V.Undef);
b_762 = (_argc751 > 5 ? _rest752[1] : V.Undef);
col_763 = (_argc751 > 6 ? _rest752[2] : V.Undef);
d_764 = (_argc751 > 7 ? _rest752[3] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, InvokeC(c_757, "p", ref _mc766[37], x_758, y_759, z_760))).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_757, "k", ref _ic767[22])) * ToNum((s_761 is var _t768 && Truthy(_t768) ? _t768 : ((V)(1D))))))))).S(")\"><path d=\"M0 -4L1 -1L4 0L1 1L0 4L-1 1L-4 0L-1 -1Z\" fill=\"").V((col_763 is var _t769 && Truthy(_t769) ? _t769 : ((V)("#ffffff")))).S("\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), (d_764 is var _t770 && Truthy(_t770) ? _t770 : ((V)(1.8))), b_762)).S("</path></g>").End()));
}, 8, "", true);
NEV_53 = InvokeC(InvokeC(NE_26, "concat", ref _mc771[38], GetI(NE_26, 0)), "join", ref _mc771[39], ((V)(";")));
seatC_54 = Fn((V _arrowThis786, int _argc772, V x_778, V y_779, V z_780, V w_781, V[] _rest773) => {
V h_782 = default;
V d_783 = default;
V col_784 = default;
V o_785 = default;
h_782 = (_argc772 > 4 ? _rest773[0] : V.Undef);
d_783 = (_argc772 > 5 ? _rest773[1] : V.Undef);
col_784 = (_argc772 > 6 ? _rest773[2] : V.Undef);
o_785 = (_argc772 > 7 ? _rest773[3] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[18], _ln[18], ((V)("y")), ((V)("rr")), Arr(x_778, z_780), ((V)((ToNum(w_781) / 2D))), ((V)((ToNum(d_783) / 2D))), ((V)((Min(ToNum(w_781), ToNum(d_783)) * 0.16))), Arr(Arr(y_779, ((V)(1.6)), ((V)(0.97))), Arr(Add(y_779, ((V)(1.6))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_779, h_782)) - 3.2))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_779, h_782)) - 1D))), ((V)(1.6)), ((V)(0.99))), Arr(Add(y_779, h_782), ((V)(4.5)), ((V)(0.96))), Arr(Add(Add(y_779, h_782), ((V)(1.4))), ((V)(11D)), ((V)(0.88)))), col_784, ((V)(1D)), ((V)("fab"))), (o_785 is var _t787 && Truthy(_t787) ? _t787 : NewObj(0).V)));
}, 8, "", true);
backC_55 = Fn((V _arrowThis802, int _argc788, V x_794, V y0_795, V y1_796, V z0_797, V[] _rest789) => {
double h_803 = 0;
V z1_798 = default;
V w_799 = default;
V col_800 = default;
V o_801 = default;
z1_798 = (_argc788 > 4 ? _rest789[0] : V.Undef);
w_799 = (_argc788 > 5 ? _rest789[1] : V.Undef);
col_800 = (_argc788 > 6 ? _rest789[2] : V.Undef);
o_801 = (_argc788 > 7 ? _rest789[3] : V.Undef);
h_803 = (ToNum(y1_796) - ToNum(y0_795));
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[19], _ln[19], ((V)("z")), ((V)("rr")), Arr(x_794, Add(y0_795, ((V)((h_803 / 2D))))), ((V)((ToNum(w_799) / 2D))), ((V)((h_803 / 2D))), ((V)((Min(ToNum(w_799), h_803) * 0.2))), Arr(Arr(z0_797, ((V)(0D)), ((V)(0.98))), Arr(((V)((ToNum(z1_798) - 3.5))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(z1_798) - 1.2))), ((V)(1.6)), ((V)(0.99))), Arr(z1_798, ((V)(4.5)), ((V)(0.95))), Arr(Add(z1_798, ((V)(1.6))), ((V)(10D)), ((V)(0.86)))), col_800, ((V)(1D)), ((V)("fab"))), (o_801 is var _t804 && Truthy(_t804) ? _t804 : NewObj(0).V)));
return default;
}, 8, "", true);
throwP_56 = Fn((V _arrowThis817, int _argc805, V x_811, V y_812, V z_813, V s_814, V[] _rest806) => {
V col_815 = default;
V o_816 = default;
col_815 = (_argc805 > 4 ? _rest806[0] : V.Undef);
o_816 = (_argc805 > 5 ? _rest806[1] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[20], _ln[20], ((V)("z")), ((V)("rr")), Arr(x_811, Add(y_812, ((V)((ToNum(s_814) / 2D))))), ((V)((ToNum(s_814) / 2D))), ((V)((ToNum(s_814) / 2D))), ((V)((ToNum(s_814) * 0.3))), Arr(Arr(((V)((ToNum(z_813) - 4.5))), ((V)(4D)), ((V)(0.82))), Arr(((V)((ToNum(z_813) - 2.6))), ((V)(1D)), ((V)(0.97))), Arr(z_813, ((V)(0D)), ((V)(1D))), Arr(Add(z_813, ((V)(2.6))), ((V)(1D)), ((V)(0.97))), Arr(Add(z_813, ((V)(4.5))), ((V)(4D)), ((V)(0.82)))), col_815, ((V)(1D)), ((V)("fab"))), (o_816 is var _t818 && Truthy(_t818) ? _t818 : NewObj(0).V)));
}, 6, "", true);
SetC(N_24, "rsofa", Fn((V _arrowThis826, int _argc819, V S_825, V _a822, V _a823, V _a824, V[] _rest820) => {
MC[] _mc861 = _mc;
IC[] _ic860 = _ic;
V nm_827 = default;
V k_828 = default;
V v_829 = default;
V shp_830 = default;
V n_831 = default;
V fl_832 = default;
V met_833 = default;
double SW_834 = 0;
double AW_835 = 0;
double Dp_836 = 0;
double ext_837 = 0;
double by_838 = 0;
V wing_839 = default;
V tuft_840 = default;
V anim_841 = default;
V pad_842 = default;
double DK_843 = 0;
double SH_844 = 0;
double top_845 = 0;
double bz0_846 = 0;
double bz1_847 = 0;
double cz1_848 = 0;
double fr_849 = 0;
double frC_850 = 0;
double bh_851 = 0;
V cols_852 = default;
double Wd_853 = 0;
V xs_854 = default;
V eL_855 = default;
V eR_856 = default;
V chaise_857 = default;
V seats_858 = default;
V parts_859 = default;
nm_827 = GetC(S_825, "nm", ref _ic860[23]);
k_828 = GetC(S_825, "k", ref _ic860[24]);
v_829 = GetC(S_825, "v", ref _ic860[25]);
shp_830 = (GetC(S_825, "shape", ref _ic860[26]) is var _t865 && Truthy(_t865) ? _t865 : ((V)((Truthy(((SEqS(v_829, "L") ? V.True : V.False) is var _t864 && Truthy(_t864) ? _t864 : InvokeC(NewRegExp(RX4, "l-shaped|sectional|banquette", ""), "test", ref _mc861[42], nm_827))) ? "L" : (Truthy(((SEqS(v_829, "U") ? V.True : V.False) is var _t863 && Truthy(_t863) ? _t863 : InvokeC(NewRegExp(RX3, "horseshoe|u-shaped|booth", ""), "test", ref _mc861[41], nm_827))) ? "U" : (Truthy(((SEqS(v_829, "pit") ? V.True : V.False) is var _t862 && Truthy(_t862) ? _t862 : InvokeC(NewRegExp(RX2, "pit sofa|curved|conversation", ""), "test", ref _mc861[40], nm_827))) ? "pit" : ""))))));
n_831 = (GetC(S_825, "n", ref _ic860[27]) is var _t866 && Truthy(_t866) ? _t866 : ((V)((SEqS(v_829, "1") ? 1D : (Truthy(InvokeC(NewRegExp(RX5, "two-seater|loveseat|2-seat|pair|bench", ""), "test", ref _mc861[43], nm_827)) ? 2D : (SEqS(shp_830, "L") ? 4D : (Truthy(shp_830) ? 5D : 3D)))))));
if (SEqN(n_831, 1D)) {
shp_830 = ((V)(""));
}
if ((SEqS(shp_830, "L") && LtN(n_831, 3D))) {
n_831 = ((V)(3D));
}
if ((SEqS(shp_830, "U") && LtN(n_831, 4D))) {
n_831 = ((V)(4D));
}
fl_832 = (GetC(S_825, "float", ref _ic860[28]) is var _t867 && Truthy(_t867) ? _t867 : InvokeC(NewRegExp(RX6, "levitat|floating|anti-grav|zero-g|hover", ""), "test", ref _mc861[44], nm_827));
met_833 = Call(metal_33, V.Undef, k_828);
SW_834 = 58D;
AW_835 = (SEqN(n_831, 1D) ? 18D : 20D);
Dp_836 = 88D;
ext_837 = 62D;
by_838 = (9D + (Truthy(fl_832) ? 14D : 0D));
wing_839 = InvokeC(NewRegExp(RX7, "wingback|throne", ""), "test", ref _mc861[45], nm_827);
tuft_840 = (((SEqS(k_828, "royal") || SEqS(k_828, "cot")) ? V.True : V.False) is var _t868 && Truthy(_t868) ? _t868 : InvokeC(NewRegExp(RX8, "tufted|chesterfield|wingback", ""), "test", ref _mc861[46], nm_827));
anim_841 = (Truthy(fl_832) ? Call(bob_47, V.Undef, ((V)(5D)), ((V)(3.2))) : ((V)("")));
pad_842 = (Truthy(fl_832) ? Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D))) : V.Null);
if (SEqS(shp_830, "pit")) {
return Call(pitSofa_57, V.Undef, S_825, n_831, fl_832, met_833, ((V)(by_838)), anim_841, pad_842);
}
DK_843 = 12D;
SH_844 = 15D;
top_845 = ((by_838 + DK_843) + SH_844);
bz0_846 = (((-Dp_836) / 2D) + 2D);
bz1_847 = (bz0_846 + 13D);
cz1_848 = (bz1_847 + 12D);
fr_849 = ((Dp_836 / 2D) - 3D);
frC_850 = (((Dp_836 / 2D) + ext_837) - 3D);
bh_851 = (Truthy(wing_839) ? 60D : (SEqS(k_828, "mod") ? 40D : 48D));
cols_852 = (SEqS(shp_830, "L") ? ((V)((ToNum(n_831) - 1D))) : (SEqS(shp_830, "U") ? ((V)((ToNum(n_831) - 2D))) : n_831));
Wd_853 = ((ToNum(cols_852) * SW_834) + (AW_835 * 2D));
xs_854 = Call(rep_39, V.Undef, cols_852, Fn((V _arrowThis876, int _argc869, V i_875, V _a872, V _a873, V _a874, V[] _rest870) => {
return ((V)(((((-Wd_853) / 2D) + AW_835) + (SW_834 * ToNum(Add(i_875, ((V)(0.5))))))));
}, 1, "", true));
eL_855 = ((SEqS(shp_830, "L") || SEqS(shp_830, "U")) ? V.True : V.False);
eR_856 = (SEqS(shp_830, "U") ? V.True : V.False);
chaise_857 = Fn((V _arrowThis884, int _argc877, V i_883, V _a880, V _a881, V _a882, V[] _rest878) => {
return ((eL_855 is var _t885 && !Truthy(_t885) ? _t885 : (SEqN(i_883, 0D) ? V.True : V.False)) is var _t887 && Truthy(_t887) ? _t887 : (eR_856 is var _t886 && !Truthy(_t886) ? _t886 : (SEqN(i_883, (ToNum(cols_852) - 1D)) ? V.True : V.False)));
}, 1, "", true);
seats_858 = Arr();
InvokeC(xs_854, "forEach", ref _mc861[49], Fn((V _arrowThis896, int _argc888, V x_894, V i_895, V _a892, V _a893, V[] _rest889) => {
MC[] _mc897 = _mc;
PushC(seats_858, ref _mc897[47], Lit(ref _sh[21], _ln[21], x_894, ((V)(((cz1_848 + fr_849) / 2D))), ((V)((top_845 + 2D)))));
if (Truthy(Call(chaise_857, V.Undef, i_895))) {
PushC(seats_858, ref _mc897[48], Lit(ref _sh[22], _ln[22], x_894, ((V)(((Dp_836 / 2D) + (ext_837 / 2D)))), ((V)((top_845 + 2D)))));
}
return default;
}, 2, "", true));
parts_859 = Fn((V _arrowThis905, int _argc898, V P_904, V _a901, V _a902, V _a903, V[] _rest899) => {
MC[] _mc925 = _mc;
IC[] _ic920 = _ic;
V o_906 = default;
V bk_907 = default;
V fab_908 = default;
V fL_909 = default;
V fD_910 = default;
double xl_911 = 0;
double xr_912 = 0;
double ze_913 = 0;
V acc_914 = default;
V spans_915 = default;
V ma_916 = default;
double mb_917 = 0;
V on_918 = default;
V mdk_919 = default;
o_906 = Arr();
bk_907 = Arr();
fab_908 = GetC(P_904, "a", ref _ic920[29]);
fL_909 = GetC(P_904, "aL", ref _ic920[30]);
fD_910 = GetC(P_904, "aD", ref _ic920[31]);
xl_911 = (((-Wd_853) / 2D) + AW_835);
xr_912 = ((Wd_853 / 2D) - AW_835);
ze_913 = (((Dp_836 / 2D) + ext_837) - 2D);
acc_914 = (SEqS(k_828, "royal") ? ((V)("#e9c66a")) : (SEqS(k_828, "junk") ? ((V)("#c9b48a")) : (SEqS(k_828, "mod") ? ((V)("#d9c7a4")) : Call(mix_22, V.Undef, (GetC(P_904, "b", ref _ic920[32]) is var _t921 && Truthy(_t921) ? _t921 : ((V)("#e9d9b0"))), ((V)("#ffffff")), ((V)(0.35))))));
if (!(Truthy(fl_832))) {
double lx_922 = 0;
double lz_923 = 0;
V L_924 = default;
lx_922 = ((Wd_853 / 2D) - 7D);
lz_923 = ((Dp_836 / 2D) - 9D);
L_924 = Arr(Arr(((V)((-lx_922))), ((V)((-lz_923)))), Arr(((V)(lx_922)), ((V)((-lz_923)))), Arr(((V)((-lx_922))), ((V)(lz_923))), Arr(((V)(lx_922)), ((V)(lz_923))));
if (Truthy(eL_855)) {
PushC(L_924, ref _mc925[50], Arr(((V)((-lx_922))), ((V)((lz_923 + ext_837)))));
}
if (Truthy(eR_856)) {
PushC(L_924, ref _mc925[51], Arr(((V)(lx_922)), ((V)((lz_923 + ext_837)))));
}
if ((Wd_853 > 200D)) {
InvokeC(L_924, "push", ref _mc925[52], Arr(((V)(0D)), ((V)((-lz_923)))), Arr(((V)(0D)), ((V)(lz_923))));
}
InvokeC(L_924, "forEach", ref _mc925[54], Fn((V _arrowThis937, int _argc926, V _a928, V _a929, V _a930, V _a931, V[] _rest927) => {
MC[] _mc938 = _mc;
V x_934 = default;
V z_936 = default;
{ V _t932 = ListOf(_a928);
{ V _t933 = GetIdx(_t932, 0D);
x_934 = _t933; }
{ V _t935 = GetIdx(_t932, 1D);
z_936 = _t935; }
}
return PushC(o_906, ref _mc938[53], (SEqS(k_828, "royal") ? Call(ball_15, V.Undef, x_934, ((V)(0D)), z_936, ((V)(4.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(4D)), ((V)(10D))))) : Call(cyl_14, V.Undef, x_934, ((V)(0D)), z_936, ((V)(2.6)), ((V)((by_838 - 3D))), met_833, Call(mt_34, V.Undef, Lit(ref _sh[24], _ln[24], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.65))), Arr(((V)((by_838 - 3D))), ((V)(0D)), ((V)(1.1)))))))));
}, 1, "", true));
} else {
PushC(o_906, ref _mc925[55], Call(cyl_14, V.Undef, ((V)(0D)), ((V)((by_838 - 7D))), ((V)(0D)), ((V)(((Wd_853 / 2D) - 16D))), ((V)(2D)), ((V)("#8fe8ff")), Call(em_25, V.Undef, Lit(ref _sh[25], _ln[25], ((V)(((Dp_836 / 2D) - 14D))), ((V)(0.55)), ((V)(20D))))));
}
spans_915 = Arr();
ma_916 = ((V)(xl_911));
mb_917 = xr_912;
if (Truthy(eL_855)) {
PushC(spans_915, ref _mc925[56], Arr(((V)(xl_911)), Add(GetI(xs_854, 0), ((V)((SW_834 / 2D)))), ((V)(ze_913))));
ma_916 = Add(GetI(xs_854, 0), ((V)((SW_834 / 2D))));
}
if (Truthy(eR_856)) {
PushC(spans_915, ref _mc925[57], Arr(((V)((ToNum(GetIdx(xs_854, (ToNum(cols_852) - 1D))) - (SW_834 / 2D)))), ((V)(xr_912)), ((V)(ze_913))));
mb_917 = (ToNum(GetIdx(xs_854, (ToNum(cols_852) - 1D))) - (SW_834 / 2D));
}
if (((mb_917 - ToNum(ma_916)) > 1D)) {
PushC(spans_915, ref _mc925[58], Arr(ma_916, ((V)(mb_917)), ((V)(((Dp_836 / 2D) - 2D)))));
}
on_918 = Fn((V _arrowThis948, int _argc939, V p_945, V S_946, V fn_947, V _a944, V[] _rest940) => {
IC[] _ic949 = _ic;
SetC(S_946, "par", p_945, ref _ic949[33]);
if (Truthy(fn_947)) {
SetC(S_946, "fn", fn_947, ref _ic949[34]);
}
return S_946;
return default;
}, 3, "", true);
mdk_919 = V.Null;
InvokeC(spans_915, "forEach", ref _mc925[60], Fn((V _arrowThis963, int _argc950, V _a952, V _a953, V _a954, V _a955, V[] _rest951) => {
MC[] _mc966 = _mc;
V dk_964 = default;
V rl_965 = default;
V a_958 = default;
V b_960 = default;
V zf_962 = default;
{ V _t956 = ListOf(_a952);
{ V _t957 = GetIdx(_t956, 0D);
a_958 = _t957; }
{ V _t959 = GetIdx(_t956, 1D);
b_960 = _t959; }
{ V _t961 = GetIdx(_t956, 2D);
zf_962 = _t961; }
}
dk_964 = Call(box_12, V.Undef, ((V)((ToNum(Add(a_958, b_960)) / 2D))), ((V)(by_838)), ((V)((ToNum(Add(((V)(bz1_847)), zf_962)) / 2D))), ((V)((ToNum(b_960) - ToNum(a_958)))), ((V)(DK_843)), ((V)((ToNum(zf_962) - bz1_847))), fD_910, Lit(ref _sh[26], _ln[26], ((V)(3D)), ((V)(2D)), ((V)("fab")), ((V)(1D))));
rl_965 = Call(box_12, V.Undef, ((V)((ToNum(Add(a_958, b_960)) / 2D))), ((V)((by_838 - 3D))), ((V)((ToNum(Add(((V)(bz0_846)), zf_962)) / 2D))), ((V)((ToNum(b_960) - ToNum(a_958)))), ((V)(3D)), ((V)((ToNum(zf_962) - bz0_846))), met_833, Call(mt_34, V.Undef, Lit(ref _sh[27], _ln[27], ((V)(2D)))));
InvokeC(o_906, "push", ref _mc966[59], rl_965, Call(on_918, V.Undef, rl_965, dk_964));
if (SEqN(zf_962, ((Dp_836 / 2D) - 2D))) {
mdk_919 = dk_964;
}
return default;
}, 1, "", true));
PushC(bk_907, ref _mc925[61], Call(slab_16, V.Undef, ((V)(0D)), ((V)(by_838)), ((V)(((bz0_846 + bz1_847) / 2D))), ((V)((xr_912 - xl_911))), ((V)((DK_843 + bh_851))), ((V)((bz1_847 - bz0_846))), fab_908, Lit(ref _sh[28], _ln[28], ((V)((SEqS(k_828, "mod") ? 6D : 10D))), ((V)(0D)), ((V)(1D)), ((V)("fab")))));
InvokeC(xs_854, "forEach", ref _mc925[66], Fn((V _arrowThis975, int _argc967, V x_973, V i_974, V _a971, V _a972, V[] _rest968) => {
MC[] _mc978 = _mc;
V bc_976 = default;
double zf_977 = 0;
bc_976 = Call(backC_55, V.Undef, x_973, ((V)((by_838 + DK_843))), ((V)((((by_838 + DK_843) + bh_851) - 3D))), ((V)(bz1_847)), ((V)(cz1_848)), ((V)((SW_834 - 3D))), fL_909);
PushC(o_906, ref _mc978[62], bc_976);
if (Truthy(tuft_840)) {
InvokeC(Arr(((V)((-14D))), ((V)(0D)), ((V)(14D))), "forEach", ref _mc978[64], Fn((V _arrowThis986, int _argc979, V t_985, V _a982, V _a983, V _a984, V[] _rest980) => {
MC[] _mc987 = _mc;
return PushC(o_906, ref _mc987[63], Call(on_918, V.Undef, bc_976, Call(ball_15, V.Undef, Add(x_973, t_985), ((V)(((by_838 + DK_843) + ((bh_851 - 3D) * 0.62)))), ((V)((cz1_848 + 0.8))), ((V)(1.5)), (SEqS(k_828, "royal") ? GOLD_27 : Call(shade_21, V.Undef, fab_908, ((V)(0.68)))), Call(mt_34, V.Undef, Lit(ref _sh[29], _ln[29], ((V)(3D)), ((V)(8D)), ((V)(1D))))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
}
zf_977 = (Truthy(Call(chaise_857, V.Undef, i_974)) ? frC_850 : fr_849);
PushC(o_906, ref _mc978[65], Call(seatC_54, V.Undef, x_973, ((V)((by_838 + DK_843))), ((V)(((cz1_848 + zf_977) / 2D))), ((V)((SW_834 - 3D))), ((V)(SH_844)), ((V)((zf_977 - cz1_848))), fL_909));
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc925[69], Fn((V _arrowThis995, int _argc988, V sg_994, V _a991, V _a992, V _a993, V[] _rest989) => {
MC[] _mc1003 = _mc;
V e_996 = default;
double z0_997 = 0;
double z1_998 = 0;
double x_999 = 0;
double ah_1000 = 0;
V t_1001 = default;
V ab_1002 = default;
e_996 = (LtN(sg_994, 0D) ? eL_855 : eR_856);
z0_997 = bz0_846;
z1_998 = (Truthy(e_996) ? ze_913 : ((Dp_836 / 2D) - 2D));
x_999 = (ToNum(sg_994) * ((Wd_853 / 2D) - (AW_835 / 2D)));
ah_1000 = (Truthy(wing_839) ? 40D : 32D);
t_1001 = (LtN(sg_994, 0D) ? bk_907 : o_906);
ab_1002 = Call(box_12, V.Undef, ((V)(x_999)), ((V)((by_838 - 3D))), ((V)(((z0_997 + z1_998) / 2D))), ((V)(AW_835)), ((V)((ah_1000 - 4D))), ((V)((z1_998 - z0_997))), fab_908, Lit(ref _sh[30], _ln[30], ((V)(6D)), ((V)(1D)), ((V)("fab"))));
InvokeC(t_1001, "push", ref _mc1003[67], ab_1002, Call(solid_11, V.Undef, Lit(ref _sh[31], _ln[31], ((V)("z")), ((V)("el")), Arr(((V)(x_999)), ((V)((by_838 + ah_1000)))), ((V)(((AW_835 / 2D) + 2D))), ((V)(7D)), ((V)(14D)), Arr(Arr(((V)(z0_997)), ((V)(2.5)), ((V)(0.85))), Arr(((V)((z0_997 + 2.5))), ((V)(0D))), Arr(((V)((z1_998 - 2.5))), ((V)(0D))), Arr(((V)(z1_998)), ((V)(2.5)), ((V)(0.85)))), fab_908, ((V)(1D)), ((V)("fab")))), Call(on_918, V.Undef, ab_1002, Call(disc_19, V.Undef, ((V)(x_999)), ((V)((by_838 + (ah_1000 * 0.45)))), ((V)((z1_998 + 0.2))), ((V)(((AW_835 / 2D) - 3D))), ((V)(1.4)), met_833, Call(mt_34, V.Undef)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))));
if (Truthy(wing_839)) {
PushC(t_1001, ref _mc1003[68], Call(slab_16, V.Undef, ((V)(x_999)), ((V)(((by_838 + ah_1000) + 7D))), ((V)((bz0_846 + 9D))), ((V)(AW_835)), ((V)(26D)), ((V)(14D)), fab_908, Lit(ref _sh[32], _ln[32], ((V)(12D)), ((V)(1D)), ((V)("fab")))));
}
return default;
}, 1, "", true));
if (GeN(n_831, 2D)) {
PushC(o_906, ref _mc925[70], Call(throwP_56, V.Undef, ((V)(((ToNum(GetI(xs_854, 0)) - (SW_834 / 2D)) + 15D))), ((V)((top_845 - 2D))), ((V)((cz1_848 + 5D))), ((V)((SEqS(k_828, "junk") ? 21D : 24D))), acc_914));
if (!SEqS(k_828, "junk")) {
PushC(o_906, ref _mc925[71], Call(throwP_56, V.Undef, ((V)((ToNum(Add(GetIdx(xs_854, (ToNum(cols_852) - 1D)), ((V)((SW_834 / 2D))))) - 15D))), ((V)((top_845 - 2D))), ((V)((cz1_848 + 5D))), ((V)(24D)), Call(shade_21, V.Undef, acc_914, ((V)(0.9)))));
}
}
if (((mb_917 - ToNum(ma_916)) > 1D)) {
V sx_1004 = default;
sx_1004 = Call(slabX_17, V.Undef, ((V)((ToNum(Add(ma_916, ((V)(mb_917)))) / 2D))), ((V)((by_838 + 1D))), ((V)(((Dp_836 / 2D) - 1.6))), ((V)((mb_917 - ToNum(ma_916)))), ((V)(2D)), ((V)(1.4)), met_833, Call(mt_34, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(1D)))));
PushC(o_906, ref _mc925[72], (Truthy(mdk_919) ? Call(on_918, V.Undef, mdk_919, sx_1004, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))) : sx_1004));
}
return Lit(ref _sh[34], _ln[34], o_906, bk_907);
return default;
}, 1, "", true);
return Lit(ref _sh[36], _ln[36], ((V)(Wd_853)), ((V)((Dp_836 + (Truthy(eL_855) ? ext_837 : 0D)))), ((V)("sit")), seats_858, anim_841, pad_842, Arr(Lit(ref _sh[35], _ln[35], ((V)(1D)), Fn((V _arrowThis1012, int _argc1005, V P_1011, V _a1008, V _a1009, V _a1010, V[] _rest1006) => {
IC[] _ic1013 = _ic;
return GetC(Call(parts_859, V.Undef, P_1011), "bk", ref _ic1013[35]);
}, 1, "build", true))), Fn((V _arrowThis1021, int _argc1014, V P_1020, V _a1017, V _a1018, V _a1019, V[] _rest1015) => {
IC[] _ic1022 = _ic;
return GetC(Call(parts_859, V.Undef, P_1020), "o", ref _ic1022[36]);
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic528[37]);
SetC(N_24, "luxSofa", Fn((V _arrowThis1030, int _argc1023, V S_1029, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
MC[] _mc1071 = _mc;
IC[] _ic1050 = _ic;
V n_1031 = default;
V st_1032 = default;
V gold_1033 = default;
V legc_1034 = default;
double SW_1035 = 0;
double AW_1036 = 0;
double Dp_1037 = 0;
double Wd_1038 = 0;
double by_1039 = 0;
V xs_1040 = default;
double ah_1041 = 0;
double bh_1042 = 0;
double bz_1043 = 0;
V brass_1044 = default;
double bf_1045 = 0;
double cz_1046 = 0;
double cd_1047 = 0;
double cf_1048 = 0;
double st0_1049 = 0;
n_1031 = (GetC(S_1029, "n", ref _ic1050[38]) is var _t1051 && Truthy(_t1051) ? _t1051 : ((V)(3D)));
st_1032 = (GetC(S_1029, "st", ref _ic1050[39]) is var _t1052 && Truthy(_t1052) ? _t1052 : ((V)("chester")));
gold_1033 = (!(!(Truthy(GetC(S_1029, "gold", ref _ic1050[40])))) ? V.True : V.False);
legc_1034 = (Truthy(gold_1033) ? GOLD_27 : (GetC(S_1029, "wood", ref _ic1050[41]) is var _t1053 && Truthy(_t1053) ? _t1053 : ((V)("#4a2c1a"))));
SW_1035 = 56D;
AW_1036 = 24D;
Dp_1037 = 88D;
Wd_1038 = ((ToNum(n_1031) * SW_1035) + (AW_1036 * 2D));
by_1039 = 16D;
xs_1040 = Call(rep_39, V.Undef, n_1031, Fn((V _arrowThis1061, int _argc1054, V i_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
return ((V)(((((-Wd_1038) / 2D) + AW_1036) + (SW_1035 * ToNum(Add(i_1060, ((V)(0.5))))))));
}, 1, "", true));
ah_1041 = (SEqS(st_1032, "chester") ? 40D : 30D);
bh_1042 = (SEqS(st_1032, "chester") ? 40D : 54D);
bz_1043 = (((-Dp_1037) / 2D) + 9D);
brass_1044 = (gold_1033 is var _t1062 && Truthy(_t1062) ? _t1062 : GetC(S_1029, "brass", ref _ic1050[42]));
bf_1045 = (SEqS(st_1032, "chester") ? (bz_1043 + 8D) : (bz_1043 + 13D));
cz_1046 = (((bf_1045 + (Dp_1037 / 2D)) - 4D) / 2D);
cd_1047 = (((Dp_1037 / 2D) - 4D) - bf_1045);
cf_1048 = (cz_1046 + (cd_1047 / 2D));
st0_1049 = (by_1039 + 30D);
return Lit(ref _sh[92], _ln[92], ((V)((Wd_1038 + 8D))), ((V)(Dp_1037)), ((V)("sit")), InvokeC(xs_1040, "map", ref _mc1071[73], Fn((V _arrowThis1070, int _argc1063, V x_1069, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
return Lit(ref _sh[37], _ln[37], x_1069, ((V)(cz_1046)), ((V)((st0_1049 + 1D))));
}, 1, "", true)), Fn((V _arrowThis1079, int _argc1072, V P_1078, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
MC[] _mc1090 = _mc;
IC[] _ic1089 = _ic;
V o_1080 = default;
V fab_1081 = default;
V fL_1082 = default;
V fD_1083 = default;
V pip_1084 = default;
V plc_1085 = default;
V lm_1086 = default;
V pil_1087 = default;
V thr_1088 = default;
o_1080 = Arr();
fab_1081 = GetC(P_1078, "a", ref _ic1089[43]);
fL_1082 = Call(shade_21, V.Undef, fab_1081, ((V)(1.07)));
fD_1083 = Call(shade_21, V.Undef, fab_1081, ((V)(0.82)));
pip_1084 = (Truthy(brass_1044) ? GOLD_27 : Call(shade_21, V.Undef, fab_1081, ((V)(0.68))));
plc_1085 = GetC(S_1029, "plinth", ref _ic1089[44]);
lm_1086 = (Truthy(gold_1033) ? Call(mt_34, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(3D)), ((V)(8D)))) : Lit(ref _sh[39], _ln[39], ((V)(3D)), ((V)(8D)), ((V)("wood"))));
pil_1087 = (GetC(S_1029, "pil", ref _ic1089[45]) is var _t1091 && Truthy(_t1091) ? _t1091 : ((V)((Truthy(InvokeC(NewRegExp(RX9, "^#(e|f|d)", "i"), "test", ref _mc1090[74], fab_1081)) ? "#8a6a48" : "#e9d9b0"))));
thr_1088 = ((V)((Truthy(InvokeC(NewRegExp(RX10, "^#(e|f)", "i"), "test", ref _mc1090[75], fab_1081)) ? "#6b4426" : "#efe4cc")));
if (Truthy(plc_1085)) {
V R_1092 = default;
InvokeC(o_1080, "push", ref _mc1090[76], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_1038 - 8D))), ((V)((by_1039 - 2D))), ((V)((Dp_1037 - 10D))), plc_1085, Lit(ref _sh[40], _ln[40], ((V)(3D)), ((V)("cer")))), Call(box_12, V.Undef, ((V)(0D)), ((V)((by_1039 - 2.4))), ((V)(0D)), ((V)((Wd_1038 - 7D))), ((V)(1.2)), ((V)((Dp_1037 - 9D))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[41], _ln[41], ((V)(3D))))));
R_1092 = Call(rng_50, V.Undef, GetC(S_1029, "nm", ref _ic1089[46]));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis1099, int _argc1093, V _a1095, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
MC[] _mc1100 = _mc;
return PushC(o_1080, ref _mc1100[77], Call(box_12, V.Undef, ((V)(((ToNum(Call(R_1092, V.Undef)) - 0.5) * (Wd_1038 - 30D)))), ((V)(((by_1039 - 6D) - (ToNum(Call(R_1092, V.Undef)) * 6D)))), ((V)(((Dp_1037 / 2D) - 4.9))), ((V)((18D + (ToNum(Call(R_1092, V.Undef)) * 20D)))), ((V)(0.6)), ((V)(0.2)), ((V)("#c9b98a")), Lit(ref _sh[42], _ln[42], ((V)(0D)), ((V)(1D)))));
}, 0, "", true));
} else {
double lx_1101 = 0;
double lz_1102 = 0;
V L_1103 = default;
double nb_1104 = 0;
lx_1101 = ((Wd_1038 / 2D) - 9D);
lz_1102 = ((Dp_1037 / 2D) - 11D);
L_1103 = Arr(Arr(((V)((-lx_1101))), ((V)((-lz_1102)))), Arr(((V)(lx_1101)), ((V)((-lz_1102)))), Arr(((V)((-lx_1101))), ((V)(lz_1102))), Arr(((V)(lx_1101)), ((V)(lz_1102))));
if (GeN(n_1031, 4D)) {
InvokeC(L_1103, "push", ref _mc1090[78], Arr(((V)(0D)), ((V)(lz_1102))), Arr(((V)(0D)), ((V)((-lz_1102)))));
}
InvokeC(L_1103, "forEach", ref _mc1090[80], Fn((V _arrowThis1116, int _argc1105, V _a1107, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
MC[] _mc1117 = _mc;
V x_1113 = default;
V z_1115 = default;
{ V _t1111 = ListOf(_a1107);
{ V _t1112 = GetIdx(_t1111, 0D);
x_1113 = _t1112; }
{ V _t1114 = GetIdx(_t1111, 1D);
z_1115 = _t1114; }
}
return InvokeC(o_1080, "push", ref _mc1117[79], Call(ball_15, V.Undef, x_1113, ((V)(2.4)), z_1115, ((V)(3.6)), legc_1034, (Truthy(gold_1033) ? Call(mt_34, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(4D)), ((V)(10D)))) : Lit(ref _sh[44], _ln[44], ((V)(4D)), ((V)(10D)), ((V)("wood"))))), Call(cyl_14, V.Undef, x_1113, ((V)(4D)), z_1115, ((V)(3D)), ((V)((by_1039 - 8D))), legc_1034, Object_assign(Lit(ref _sh[45], _ln[45], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(((by_1039 - 8D) * 0.5))), ((V)(0D)), ((V)(1.15))), Arr(((V)((by_1039 - 8D))), ((V)(0D)), ((V)(0.8))))), (Truthy(gold_1033) ? Lit(ref _sh[46], _ln[46], ((V)("metal"))) : Lit(ref _sh[47], _ln[47], ((V)("wood")))))), Call(cyl_14, V.Undef, x_1113, ((V)(0D)), z_1115, ((V)(2.6)), ((V)(1.4)), (Truthy(brass_1044) ? GOLD_27 : ((V)("#2a1a10"))), Call(mt_34, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(8D))))));
}, 1, "", true));
PushC(o_1080, ref _mc1090[81], Call(box_12, V.Undef, ((V)(0D)), ((V)((by_1039 - 6D))), ((V)(0D)), ((V)((Wd_1038 - 6D))), ((V)(5D)), ((V)((Dp_1037 - 8D))), legc_1034, (Truthy(gold_1033) ? Call(mt_34, V.Undef, Lit(ref _sh[49], _ln[49], ((V)(3D)))) : Lit(ref _sh[50], _ln[50], ((V)(3D)), ((V)("wood"))))));
nb_1104 = System.Math.Floor(((Wd_1038 - 16D) / 7D));
Call(rep_39, V.Undef, ((V)(nb_1104)), Fn((V _arrowThis1125, int _argc1118, V i_1124, V _a1121, V _a1122, V _a1123, V[] _rest1119) => {
MC[] _mc1126 = _mc;
return PushC(o_1080, ref _mc1126[82], Call(ball_15, V.Undef, ((V)(((((-Wd_1038) / 2D) + 8D) + ((ToNum(Add(i_1124, ((V)(0.5)))) * (Wd_1038 - 16D)) / nb_1104)))), ((V)((by_1039 - 4.8))), ((V)(((Dp_1037 / 2D) - 3.6))), ((V)(1.3)), (Truthy(gold_1033) ? GOLD_27 : Call(shade_21, V.Undef, legc_1034, ((V)(1.25)))), Object_assign(Lit(ref _sh[51], _ln[51], ((V)(0.6)), ((V)(1D))), lm_1086)));
}, 1, "", true));
PushC(o_1080, ref _mc1090[83], Call(ball_15, V.Undef, ((V)(0D)), ((V)((by_1039 - 5D))), ((V)(((Dp_1037 / 2D) - 3.2))), ((V)(4.2)), (Truthy(gold_1033) ? GOLD_27 : Call(shade_21, V.Undef, legc_1034, ((V)(1.2)))), Object_assign(Lit(ref _sh[52], _ln[52], ((V)(0.7)), ((V)(0.5))), lm_1086)));
if (Truthy(gold_1033)) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1090[85], Fn((V _arrowThis1134, int _argc1127, V sg_1133, V _a1130, V _a1131, V _a1132, V[] _rest1128) => {
MC[] _mc1135 = _mc;
return PushC(o_1080, ref _mc1135[84], Call(ball_15, V.Undef, ((V)((ToNum(sg_1133) * 14D))), ((V)((by_1039 - 5D))), ((V)(((Dp_1037 / 2D) - 3.4))), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[53], _ln[53], ((V)(0.6)), ((V)(0.5)), ((V)(3D)), ((V)(8D))))));
}, 1, "", true));
}
}
InvokeC(o_1080, "push", ref _mc1090[86], Call(box_12, V.Undef, ((V)(0D)), ((V)(by_1039)), ((V)((((bf_1045 + (Dp_1037 / 2D)) - 3D) / 2D))), ((V)((Wd_1038 - (AW_1036 * 2D)))), ((V)(16D)), ((V)((((Dp_1037 / 2D) - 3D) - bf_1045))), fD_1083, Lit(ref _sh[54], _ln[54], ((V)(4D)), ((V)(3D)), ((V)("fab")))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((by_1039 + 0.6))), ((V)(((Dp_1037 / 2D) - 2.6))), ((V)((Wd_1038 - 10D))), ((V)(1.6)), ((V)(1.6)), pip_1084, (Truthy(brass_1044) ? Call(mt_34, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(0.8)))) : Lit(ref _sh[56], _ln[56], ((V)(0.8)), ((V)("fab"))))));
if (Truthy(brass_1044)) {
double nn_1136 = 0;
nn_1136 = System.Math.Floor(((Wd_1038 - 20D) / 5D));
Call(rep_39, V.Undef, ((V)(nn_1136)), Fn((V _arrowThis1144, int _argc1137, V i_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
MC[] _mc1145 = _mc;
return PushC(o_1080, ref _mc1145[87], Call(ball_15, V.Undef, ((V)(((((-Wd_1038) / 2D) + 10D) + ((ToNum(Add(i_1143, ((V)(0.5)))) * (Wd_1038 - 20D)) / nn_1136)))), ((V)((by_1039 + 4D))), ((V)(((Dp_1037 / 2D) - 2D))), ((V)(0.95)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(3D)), ((V)(6D)), ((V)(1D))))));
}, 1, "", true));
}
InvokeC(xs_1040, "forEach", ref _mc1090[92], Fn((V _arrowThis1153, int _argc1146, V x_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1154 = _mc;
PushC(o_1080, ref _mc1154[88], Call(seatC_54, V.Undef, x_1152, ((V)((by_1039 + 16D))), ((V)(cz_1046)), ((V)((SW_1035 - 3D))), ((V)(14D)), ((V)(cd_1047)), fL_1082));
InvokeC(Arr(((V)((by_1039 + 17D))), ((V)((by_1039 + 28.2)))), "forEach", ref _mc1154[90], Fn((V _arrowThis1162, int _argc1155, V y_1161, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
MC[] _mc1163 = _mc;
return PushC(o_1080, ref _mc1163[89], Call(slabX_17, V.Undef, x_1152, y_1161, ((V)((cf_1048 + 0.2))), ((V)((SW_1035 - 9D))), ((V)(1.1)), ((V)(1.1)), pip_1084, (Truthy(brass_1044) ? Call(mt_34, V.Undef, Lit(ref _sh[58], _ln[58], ((V)(0.5)), ((V)(1D)))) : Lit(ref _sh[59], _ln[59], ((V)(0.5)), ((V)("fab")), ((V)(1D))))));
}, 1, "", true));
if (SEqS(st_1032, "chester")) {
PushC(o_1080, ref _mc1154[91], Call(ball_15, V.Undef, x_1152, ((V)((st0_1049 + 0.6))), ((V)((cz_1046 + 2D))), ((V)(1.6)), (Truthy(brass_1044) ? GOLD_27 : Call(shade_21, V.Undef, fab_1081, ((V)(0.6)))), Call(mt_34, V.Undef, Lit(ref _sh[60], _ln[60], ((V)(0.5)), ((V)(3D)), ((V)(8D)), ((V)(1D))))));
}
return default;
}, 1, "", true));
PushC(o_1080, ref _mc1090[93], Call(slab_16, V.Undef, ((V)(0D)), ((V)(by_1039)), ((V)(bz_1043)), ((V)((Wd_1038 - (AW_1036 * 2D)))), ((V)((12D + bh_1042))), ((V)(16D)), fab_1081, Lit(ref _sh[61], _ln[61], ((V)((SEqS(st_1032, "chester") ? 6D : 14D))), ((V)(0D)), ((V)(1D)), ((V)("fab")))));
if (SEqS(st_1032, "chester")) {
double rows_1164 = 0;
double cols_1165 = 0;
rows_1164 = 3D;
cols_1165 = ((ToNum(n_1031) * 3D) + 1D);
Call(rep_39, V.Undef, ((V)(rows_1164)), Fn((V _arrowThis1173, int _argc1166, V j_1172, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
return Call(rep_39, V.Undef, ((V)((cols_1165 - (ToNum(j_1172) % 2D)))), Fn((V _arrowThis1181, int _argc1174, V i_1180, V _a1177, V _a1178, V _a1179, V[] _rest1175) => {
MC[] _mc1184 = _mc;
double x_1182 = 0;
double y_1183 = 0;
x_1182 = ((((-Wd_1038) / 2D) + AW_1036) + (((Wd_1038 - (AW_1036 * 2D)) * ToNum(Add(i_1180, ((V)((NumTruthy((ToNum(j_1172) % 2D)) ? 1D : 0.5)))))) / cols_1165));
y_1183 = ((by_1039 + 34D) + (ToNum(j_1172) * 9D));
InvokeC(o_1080, "push", ref _mc1184[94], Call(ball_15, V.Undef, ((V)(x_1182)), ((V)(y_1183)), ((V)((bz_1043 + 8.1))), ((V)(3.6)), Call(shade_21, V.Undef, fab_1081, ((V)(0.8))), Lit(ref _sh[62], _ln[62], ((V)(0.22)), ((V)(3D)), ((V)(10D)), ((V)(1D)), ((V)(0D)))), Call(ball_15, V.Undef, ((V)(x_1182)), ((V)(y_1183)), ((V)((bz_1043 + 8.7))), ((V)(1.8)), (Truthy(brass_1044) ? GOLD_27 : Call(shade_21, V.Undef, fab_1081, ((V)(0.58)))), Call(mt_34, V.Undef, Lit(ref _sh[63], _ln[63], ((V)(3D)), ((V)(8D)), ((V)(1D))))));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(o_1080, "push", ref _mc1090[95], Call(solid_11, V.Undef, Lit(ref _sh[64], _ln[64], ((V)("x")), ((V)("el")), Arr(((V)((bz_1043 + 2D))), ((V)(((by_1039 + 12D) + bh_1042)))), ((V)(9D)), ((V)(6D)), ((V)(14D)), Arr(Arr(((V)(((((-Wd_1038) / 2D) + AW_1036) - 2D))), ((V)(2.5)), ((V)(0.85))), Arr(((V)(((((-Wd_1038) / 2D) + AW_1036) + 1D))), ((V)(0D))), Arr(((V)((((Wd_1038 / 2D) - AW_1036) - 1D))), ((V)(0D))), Arr(((V)((((Wd_1038 / 2D) - AW_1036) + 2D))), ((V)(2.5)), ((V)(0.85)))), fab_1081, ((V)(1D)))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((((by_1039 + 12D) + bh_1042) - 5.4))), ((V)((bz_1043 + 9.4))), ((V)(((Wd_1038 - (AW_1036 * 2D)) - 2D))), ((V)(1.4)), ((V)(1.2)), pip_1084, (Truthy(brass_1044) ? Call(mt_34, V.Undef, Lit(ref _sh[65], _ln[65], ((V)(0.6)))) : Lit(ref _sh[66], _ln[66], ((V)(0.6)), ((V)("fab"))))));
if (Truthy(gold_1033)) {
PushC(o_1080, ref _mc1090[96], Call(ball_15, V.Undef, ((V)(0D)), ((V)((((by_1039 + 12D) + bh_1042) + 6D))), ((V)((bz_1043 + 2D))), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[67], _ln[67], ((V)(0.8)), ((V)(0.5)), ((V)(4D)), ((V)(10D))))));
}
} else {
InvokeC(xs_1040, "forEach", ref _mc1090[99], Fn((V _arrowThis1192, int _argc1185, V x_1191, V _a1188, V _a1189, V _a1190, V[] _rest1186) => {
MC[] _mc1202 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(0D)), ((V)(1D))), "forEach", ref _mc1202[98], Fn((V _arrowThis1200, int _argc1193, V t_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1201 = _mc;
return PushC(o_1080, ref _mc1201[97], Call(pillowZ_20, V.Undef, Add(x_1191, ((V)((ToNum(t_1199) * 17D)))), ((V)((by_1039 + 16D))), ((V)((bz_1043 + 9D))), ((V)(16D)), ((V)((bh_1042 - 6D))), ((V)(8D)), (Truthy(t_1199) ? fab_1081 : fL_1082)));
}, 1, "", true));
}, 1, "", true));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1090[106], Fn((V _arrowThis1210, int _argc1203, V sg_1209, V _a1206, V _a1207, V _a1208, V[] _rest1204) => {
MC[] _mc1219 = _mc;
double x_1211 = 0;
double z0_1212 = 0;
double z1_1213 = 0;
double xr_1214 = 0;
double bx_1215 = 0;
double bc_1216 = 0;
double zA_1217 = 0;
double zB_1218 = 0;
x_1211 = (ToNum(sg_1209) * ((Wd_1038 / 2D) - (AW_1036 / 2D)));
z0_1212 = (((-Dp_1037) / 2D) + 3D);
z1_1213 = ((Dp_1037 / 2D) - 3D);
xr_1214 = (x_1211 + (ToNum(sg_1209) * 2D));
InvokeC(o_1080, "push", ref _mc1219[100], Call(box_12, V.Undef, ((V)(x_1211)), ((V)(by_1039)), ((V)(((z0_1212 + z1_1213) / 2D))), ((V)(AW_1036)), ((V)(ah_1041)), ((V)((z1_1213 - z0_1212))), fab_1081, Lit(ref _sh[68], _ln[68], ((V)(6D)), ((V)(1D)), ((V)("fab")))), Call(solid_11, V.Undef, Lit(ref _sh[69], _ln[69], ((V)("z")), ((V)("el")), Arr(((V)(xr_1214)), ((V)((by_1039 + ah_1041)))), ((V)(((AW_1036 / 2D) + 4D))), ((V)(8D)), ((V)(16D)), Arr(Arr(((V)(z0_1212)), ((V)(2.5)), ((V)(0.85))), Arr(((V)((z0_1212 + 2.5))), ((V)(0D))), Arr(((V)((z1_1213 - 2.5))), ((V)(0D))), Arr(((V)(z1_1213)), ((V)(2.5)), ((V)(0.85)))), fab_1081, ((V)(1D)))));
InvokeC(o_1080, "push", ref _mc1219[101], Call(box_12, V.Undef, ((V)(x_1211)), ((V)((by_1039 + 2D))), ((V)((z1_1213 + 0.1))), ((V)((AW_1036 - 7D))), ((V)((ah_1041 - 8D))), ((V)(1D)), Call(shade_21, V.Undef, fab_1081, ((V)(0.92))), Lit(ref _sh[70], _ln[70], ((V)(3D)), ((V)(1D)), ((V)("fab")))), Call(disc_19, V.Undef, ((V)(xr_1214)), ((V)((by_1039 + ah_1041))), ((V)((z1_1213 + 0.3))), ((V)(((AW_1036 / 2D) + 1D))), ((V)(1.2)), Call(shade_21, V.Undef, fab_1081, ((V)(0.9))), Lit(ref _sh[71], _ln[71], ((V)("fab")))));
PushC(o_1080, ref _mc1219[102], Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[72], _ln[72], ((V)("z")), ((V)("arc")), Arr(((V)(xr_1214)), ((V)((by_1039 + ah_1041)))), ((V)(((AW_1036 / 2D) + 1.6))), ((V)(8.6)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_31))), ((V)(18D)), Arr(Arr(((V)((z1_1213 + 0.9))), ((V)(0D))), Arr(((V)((z1_1213 + 1.7))), ((V)(0D)))), pip_1084, ((V)(1D))), (Truthy(brass_1044) ? Lit(ref _sh[73], _ln[73], ((V)("metal"))) : Lit(ref _sh[74], _ln[74], ((V)("fab")))))));
PushC(o_1080, ref _mc1219[103], Call(ball_15, V.Undef, ((V)(xr_1214)), ((V)((by_1039 + ah_1041))), ((V)((z1_1213 + 1.6))), ((V)(2.8)), (Truthy(gold_1033) ? GOLD_27 : Call(shade_21, V.Undef, fab_1081, ((V)(0.75)))), Object_assign(Lit(ref _sh[75], _ln[75], ((V)(0.5))), (Truthy(gold_1033) ? Call(mt_34, V.Undef, Lit(ref _sh[76], _ln[76], ((V)(4D)), ((V)(10D)))) : Lit(ref _sh[77], _ln[77], ((V)(4D)), ((V)(10D)), ((V)("fab")))))));
if (Truthy(brass_1044)) {
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis1227, int _argc1220, V i_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
MC[] _mc1228 = _mc;
return PushC(o_1080, ref _mc1228[104], Call(ball_15, V.Undef, ((V)(x_1211)), ((V)(((by_1039 + 4D) + ((ToNum(i_1226) * (ah_1041 - 12D)) / 5D)))), ((V)((z1_1213 + 0.8))), ((V)(1.1)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[78], _ln[78], ((V)(3D)), ((V)(6D)), ((V)(1D))))));
}, 1, "", true));
}
bx_1215 = (ToNum(sg_1209) * (((Wd_1038 / 2D) - AW_1036) - 7.5));
bc_1216 = (st0_1049 + 6.6);
zA_1217 = (bf_1045 + 4D);
zB_1218 = ((Dp_1037 / 2D) - 10D);
InvokeC(o_1080, "push", ref _mc1219[105], Call(solid_11, V.Undef, Lit(ref _sh[79], _ln[79], ((V)("z")), ((V)("el")), Arr(((V)(bx_1215)), ((V)(bc_1216))), ((V)(7D)), ((V)(7D)), ((V)(14D)), Arr(Arr(((V)(zA_1217)), ((V)(0D)), ((V)(0.72))), Arr(((V)((zA_1217 + 1.6))), ((V)(0D)), ((V)(1D))), Arr(((V)((zB_1218 - 1.6))), ((V)(0D)), ((V)(1D))), Arr(((V)(zB_1218)), ((V)(0D)), ((V)(0.72)))), Call(shade_21, V.Undef, fab_1081, ((V)(1.14))), ((V)(1D)), ((V)("fab")))), Call(disc_19, V.Undef, ((V)(bx_1215)), ((V)(bc_1216)), ((V)(zB_1218)), ((V)(4.8)), ((V)(0.5)), pip_1084, (Truthy(brass_1044) ? Call(mt_34, V.Undef) : Lit(ref _sh[80], _ln[80], ((V)("fab"))))), Call(ball_15, V.Undef, ((V)(bx_1215)), ((V)((bc_1216 - 1.6))), ((V)((zB_1218 + 0.4))), ((V)(1.6)), (Truthy(brass_1044) ? GOLD_27 : pip_1084), Call(mt_34, V.Undef, Lit(ref _sh[81], _ln[81], ((V)(0.6)), ((V)(3D)), ((V)(8D))))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1090[110], Fn((V _arrowThis1236, int _argc1229, V sg_1235, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
MC[] _mc1239 = _mc;
double px_1237 = 0;
V pc_1238 = default;
px_1237 = (ToNum(sg_1235) * (((Wd_1038 / 2D) - AW_1036) - 31D));
pc_1238 = (LtN(sg_1235, 0D) ? pil_1087 : Call(shade_21, V.Undef, pil_1087, ((V)(0.88))));
InvokeC(o_1080, "push", ref _mc1239[107], Call(throwP_56, V.Undef, ((V)(px_1237)), ((V)((st0_1049 - 1.6))), ((V)((bf_1045 + 5.6))), ((V)(26D)), pc_1238), Call(slabX_17, V.Undef, ((V)(px_1237)), ((V)((st0_1049 + 23.4))), ((V)((bf_1045 + 7.2))), ((V)(22D)), ((V)(1D)), ((V)(1D)), Call(shade_21, V.Undef, pc_1238, ((V)(0.7))), Lit(ref _sh[82], _ln[82], ((V)(0.5)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-12D))), ((V)(12D))), "forEach", ref _mc1239[109], Fn((V _arrowThis1247, int _argc1240, V t_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
MC[] _mc1248 = _mc;
return PushC(o_1080, ref _mc1248[108], Call(ball_15, V.Undef, Add(((V)(px_1237)), t_1246), ((V)((st0_1049 + 22D))), ((V)((bf_1045 + 6D))), ((V)(1.6)), (Truthy(brass_1044) ? GOLD_27 : Call(shade_21, V.Undef, pc_1238, ((V)(0.7)))), Lit(ref _sh[83], _ln[83], ((V)(1.6)), ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
return default;
}, 1, "", true));
if (GeN(n_1031, 3D)) {
V lc_1249 = default;
lc_1249 = (Truthy(GetC(S_1029, "pil", ref _ic1089[48])) ? Call(shade_21, V.Undef, GetC(S_1029, "pil", ref _ic1089[47]), ((V)(1.1))) : Call(shade_21, V.Undef, fab_1081, ((V)(1.18))));
InvokeC(o_1080, "push", ref _mc1090[111], Call(solid_11, V.Undef, Lit(ref _sh[84], _ln[84], ((V)("z")), ((V)("rr")), Arr(((V)(0D)), ((V)((st0_1049 + 6.6)))), ((V)(18D)), ((V)(8D)), ((V)(7D)), Arr(Arr(((V)((bf_1045 + 1D))), ((V)(3D)), ((V)(0.82))), Arr(((V)((bf_1045 + 3D))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((bf_1045 + 5D))), ((V)(0D)), ((V)(1D))), Arr(((V)((bf_1045 + 7D))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((bf_1045 + 9D))), ((V)(3D)), ((V)(0.82)))), lc_1249, ((V)(1D)), ((V)("fab")))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((st0_1049 + 6D))), ((V)((bf_1045 + 9.2))), ((V)(30D)), ((V)(1.2)), ((V)(0.5)), pip_1084, (Truthy(brass_1044) ? Call(mt_34, V.Undef, Lit(ref _sh[85], _ln[85], ((V)(0.4)), ((V)(1D)))) : Lit(ref _sh[86], _ln[86], ((V)(0.4)), ((V)("fab")), ((V)(1D))))));
}
{
double x_1250 = 0;
double tz_1251 = 0;
x_1250 = ((-((Wd_1038 / 2D) - (AW_1036 / 2D))) - 2D);
tz_1251 = 2D;
InvokeC(o_1080, "push", ref _mc1090[112], Call(box_12, V.Undef, ((V)(x_1250)), ((V)(((by_1039 + ah_1041) + 5.6))), ((V)(tz_1251)), ((V)((AW_1036 + 6D))), ((V)(3.2)), ((V)(30D)), thr_1088, Lit(ref _sh[87], _ln[87], ((V)(1.6)), ((V)(1.4)), ((V)(1D)), ((V)("fab")))), Call(box_12, V.Undef, ((V)((((-Wd_1038) / 2D) - 2.6))), ((V)(((by_1039 + ah_1041) - 16D))), ((V)(tz_1251)), ((V)(2.6)), ((V)(24D)), ((V)(30D)), thr_1088, Lit(ref _sh[88], _ln[88], ((V)(1.2)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-9D))), ((V)(9D))), "forEach", ref _mc1090[114], Fn((V _arrowThis1259, int _argc1252, V dz_1258, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
MC[] _mc1260 = _mc;
return InvokeC(o_1080, "push", ref _mc1260[113], Call(box_12, V.Undef, ((V)(x_1250)), ((V)(((by_1039 + ah_1041) + 8.9))), Add(((V)(tz_1251)), dz_1258), ((V)((AW_1036 + 6.4))), ((V)(0.3)), ((V)(3D)), pil_1087, Lit(ref _sh[89], _ln[89], ((V)(0D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)((((-Wd_1038) / 2D) - 4D))), ((V)(((by_1039 + ah_1041) - 16D))), Add(((V)(tz_1251)), dz_1258), ((V)(0.3)), ((V)(24.4)), ((V)(3D)), pil_1087, Lit(ref _sh[90], _ln[90], ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis1268, int _argc1261, V i_1267, V _a1264, V _a1265, V _a1266, V[] _rest1262) => {
MC[] _mc1269 = _mc;
return PushC(o_1080, ref _mc1269[115], Call(box_12, V.Undef, ((V)((((-Wd_1038) / 2D) - 2.6))), ((V)(((by_1039 + ah_1041) - 20D))), ((V)(((tz_1251 - 13D) + (ToNum(i_1267) * 3.7)))), ((V)(1D)), ((V)(4D)), ((V)(1D)), Call(shade_21, V.Undef, thr_1088, ((V)(0.9))), Lit(ref _sh[91], _ln[91], ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
}
return o_1080;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic528[49]);
POP_58 = Arr(((V)("#fff6dc")), ((V)("#fbeab8")), ((V)("#fffaf0")), ((V)("#f6dc94")));
kern_59 = FnTup((V _arrowThis1281, int _argc1270, V x_1276, V y_1277, V z_1278, V s_1279, V[] _rest1271) => {
V i_1280 = default;
i_1280 = (_argc1270 > 4 ? _rest1271[0] : V.Undef);
return new Tup(Call(ball_15, V.Undef, x_1276, y_1277, z_1278, ((V)((1.8 * ToNum(s_1279)))), GetIdx(POP_58, (ToNum(i_1280) % 4D)), Lit(ref _sh[93], _ln[93], ((V)(3D)), ((V)(7D)), ((V)(0D)))), Call(ball_15, V.Undef, Add(x_1276, ((V)(((1.15 * ToNum(s_1279)) * FdLibm.Cos(ToNum(i_1280)))))), Add(y_1277, ((V)((0.9 * ToNum(s_1279))))), Add(z_1278, ((V)(((1.15 * ToNum(s_1279)) * FdLibm.Sin(ToNum(i_1280)))))), ((V)((1.35 * ToNum(s_1279)))), GetIdx(POP_58, (ToNum(Add(i_1280, ((V)(1D)))) % 4D)), Lit(ref _sh[94], _ln[94], ((V)(3D)), ((V)(6D)), ((V)(0D)))));
}, 5, "", true);
heap_60 = Fn((V _arrowThis1298, int _argc1282, V o_1288, V x_1289, V y_1290, V z_1291, V[] _rest1283) => {
MC[] _mc1300 = _mc;
V R_1299 = default;
V rx_1292 = default;
V rz_1293 = default;
V h_1294 = default;
V n_1295 = default;
V seed_1296 = default;
V s_1297 = default;
rx_1292 = (_argc1282 > 4 ? _rest1283[0] : V.Undef);
rz_1293 = (_argc1282 > 5 ? _rest1283[1] : V.Undef);
h_1294 = (_argc1282 > 6 ? _rest1283[2] : V.Undef);
n_1295 = (_argc1282 > 7 ? _rest1283[3] : V.Undef);
seed_1296 = (_argc1282 > 8 ? _rest1283[4] : V.Undef);
s_1297 = (_argc1282 > 9 ? _rest1283[5] : V.Undef);
R_1299 = Call(rng_50, V.Undef, seed_1296);
PushC(o_1288, ref _mc1300[116], Call(ball_15, V.Undef, x_1289, ((V)((ToNum(y_1290) - ToNum(h_1294)))), z_1291, rx_1292, ((V)("#f8e8b8")), Lit(ref _sh[95], _ln[95], ((V)((ToNum(rz_1293) / ToNum(rx_1292)))), ((V)((ToNum(h_1294) / ToNum(rx_1292)))), ((V)(4D)), ((V)(14D)), ((V)(0D)))));
Call(rep_39, V.Undef, n_1295, Fn((V _arrowThis1308, int _argc1301, V i_1307, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
double a_1309 = 0;
double t_1310 = 0;
a_1309 = ((ToNum(Call(R_1299, V.Undef)) * 2D) * PI_31);
t_1310 = (System.Math.Sqrt(ToNum(Call(R_1299, V.Undef))) * 0.9);
InvokeSpread(o_1288, "push", new ArrBuilder().Spread(Call(kern_59, V.Undef, Add(x_1289, ((V)(((ToNum(rx_1292) * t_1310) * FdLibm.Cos(a_1309))))), ((V)((ToNum(Add(y_1290, ((V)((ToNum(h_1294) * System.Math.Sqrt((1D - (t_1310 * t_1310)))))))) - (1.6 * ToNum((s_1297 is var _t1311 && Truthy(_t1311) ? _t1311 : ((V)(1D)))))))), Add(z_1291, ((V)(((ToNum(rz_1293) * t_1310) * FdLibm.Sin(a_1309))))), (s_1297 is var _t1312 && Truthy(_t1312) ? _t1312 : ((V)(1D))), i_1307)).V);
return default;
}, 1, "", true));
return default;
}, 10, "", true);
plateF_61 = Fn((V _arrowThis1325, int _argc1313, V x_1319, V y_1320, V z_1321, V r_1322, V[] _rest1314) => {
V col_1323 = default;
V o_1324 = default;
col_1323 = (_argc1313 > 4 ? _rest1314[0] : V.Undef);
o_1324 = (_argc1313 > 5 ? _rest1314[1] : V.Undef);
return Call(cyl_14, V.Undef, x_1319, y_1320, z_1321, r_1322, ((V)(2.2)), (col_1323 is var _t1326 && Truthy(_t1326) ? _t1326 : ((V)("#fbf8f2"))), Object_assign(Lit(ref _sh[96], _ln[96], ((V)(22D)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(0.9)), ((V)(0D)), ((V)(0.64))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(2.2)), ((V)(0D)), ((V)(1D))))), (o_1324 is var _t1327 && Truthy(_t1327) ? _t1327 : NewObj(0).V)));
}, 6, "", true);
SPR_62 = Arr(((V)("#ff6ad5")), ((V)("#ffd66b")), ((V)("#6ac8ff")), ((V)("#a6f06a")), ((V)("#ffffff")), ((V)("#ff9d4a")));
sprinkles_63 = Fn((V _arrowThis1341, int _argc1328, V o_1334, V x_1335, V y_1336, V z_1337, V[] _rest1329) => {
V R_1342 = default;
V r_1338 = default;
V n_1339 = default;
V seed_1340 = default;
r_1338 = (_argc1328 > 4 ? _rest1329[0] : V.Undef);
n_1339 = (_argc1328 > 5 ? _rest1329[1] : V.Undef);
seed_1340 = (_argc1328 > 6 ? _rest1329[2] : V.Undef);
R_1342 = Call(rng_50, V.Undef, seed_1340);
Call(rep_39, V.Undef, n_1339, Fn((V _arrowThis1350, int _argc1343, V i_1349, V _a1346, V _a1347, V _a1348, V[] _rest1344) => {
MC[] _mc1353 = _mc;
double a_1351 = 0;
double t_1352 = 0;
a_1351 = ((ToNum(Call(R_1342, V.Undef)) * 2D) * PI_31);
t_1352 = (0.35 + (ToNum(Call(R_1342, V.Undef)) * 0.6));
PushC(o_1334, ref _mc1353[117], Call(box_12, V.Undef, Add(x_1335, ((V)(((FdLibm.Cos(a_1351) * ToNum(r_1338)) * t_1352)))), y_1336, Add(z_1337, ((V)(((FdLibm.Sin(a_1351) * ToNum(r_1338)) * t_1352)))), ((V)(2D)), ((V)(0.5)), ((V)(0.7)), GetIdx(SPR_62, (ToNum(i_1349) % 6D)), Lit(ref _sh[97], _ln[97], ((V)((ToNum(Call(R_1342, V.Undef)) * PI_31))), ((V)(0.3)), ((V)(1D)))));
return default;
}, 1, "", true));
return default;
}, 7, "", true);
apple_64 = Fn((V _arrowThis1365, int _argc1354, V x_1360, V y_1361, V z_1362, V col_1363, V[] _rest1355) => {
V s_1364 = default;
s_1364 = (_argc1354 > 4 ? _rest1355[0] : V.Undef);
s_1364 = (s_1364 is var _t1366 && Truthy(_t1366) ? _t1366 : ((V)(1D)));
return Arr(Call(ball_15, V.Undef, x_1360, y_1361, z_1362, ((V)((6.4 * ToNum(s_1364)))), col_1363, Lit(ref _sh[98], _ln[98], ((V)(0.9)), ((V)(6D)), ((V)(14D)))), Call(ball_15, V.Undef, x_1360, Add(y_1361, ((V)((10.6 * ToNum(s_1364))))), z_1362, ((V)((2.2 * ToNum(s_1364)))), Call(shade_21, V.Undef, col_1363, ((V)(0.82))), Lit(ref _sh[99], _ln[99], ((V)(0.35)), ((V)(3D)), ((V)(8D)), ((V)(0D)))), Call(cyl_14, V.Undef, x_1360, Add(y_1361, ((V)((10.8 * ToNum(s_1364))))), z_1362, ((V)(0.6)), ((V)((3D * ToNum(s_1364)))), ((V)("#5a3a20")), Lit(ref _sh[100], _ln[100], ((V)(4D)))), Call(ball_15, V.Undef, Add(x_1360, ((V)((2.2 * ToNum(s_1364))))), Add(y_1361, ((V)((12.6 * ToNum(s_1364))))), z_1362, ((V)((2.2 * ToNum(s_1364)))), ((V)("#5fa84a")), Lit(ref _sh[101], _ln[101], ((V)(1.5)), ((V)(0.35)), ((V)(3D)), ((V)(8D)))));
return default;
}, 5, "", true);
orange_65 = FnTup((V _arrowThis1377, int _argc1367, V x_1373, V y_1374, V z_1375, V s_1376, V[] _rest1368) => {
s_1376 = (s_1376 is var _t1378 && Truthy(_t1378) ? _t1378 : ((V)(1D)));
return new Tup(Call(ball_15, V.Undef, x_1373, y_1374, z_1375, ((V)((6.6 * ToNum(s_1376)))), ((V)("#f2932c")), Lit(ref _sh[102], _ln[102], ((V)(6D)), ((V)(14D)))), Call(ball_15, V.Undef, x_1373, Add(y_1374, ((V)((12.8 * ToNum(s_1376))))), Add(z_1375, ((V)(0.6))), ((V)((1.1 * ToNum(s_1376)))), ((V)("#6a8a3a")), Lit(ref _sh[103], _ln[103], ((V)(3D)), ((V)(6D)))), Call(ball_15, V.Undef, Add(x_1373, ((V)(1.4))), Add(y_1374, ((V)((12.4 * ToNum(s_1376))))), z_1375, ((V)((1.8 * ToNum(s_1376)))), ((V)("#5fa84a")), Lit(ref _sh[104], _ln[104], ((V)(1.4)), ((V)(0.35)), ((V)(3D)), ((V)(6D)))));
return default;
}, 4, "", true);
straw_66 = FnTup((V _arrowThis1389, int _argc1379, V x_1385, V y_1386, V z_1387, V s_1388, V[] _rest1380) => {
s_1388 = (s_1388 is var _t1390 && Truthy(_t1390) ? _t1390 : ((V)(1D)));
return new Tup(Call(ball_15, V.Undef, x_1385, y_1386, z_1387, ((V)((2.6 * ToNum(s_1388)))), ((V)("#d9283b")), Lit(ref _sh[105], _ln[105], ((V)(1.25)), ((V)(4D)), ((V)(10D)))), Call(ball_15, V.Undef, x_1385, Add(y_1386, ((V)((5.6 * ToNum(s_1388))))), z_1387, ((V)((2D * ToNum(s_1388)))), ((V)("#4f9a3a")), Lit(ref _sh[106], _ln[106], ((V)(0.35)), ((V)(2D)), ((V)(8D)), ((V)(0D)))));
return default;
}, 4, "", true);
SetC(N_24, "fFruitBowl", Fn((V _arrowThis1398, int _argc1391, V S_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
return Lit(ref _sh[114], _ln[114], ((V)(56D)), ((V)(52D)), Fn((V _arrowThis1406, int _argc1399, V P_1405, V _a1402, V _a1403, V _a1404, V[] _rest1400) => {
MC[] _mc1423 = _mc;
V o_1407 = default;
o_1407 = Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(3D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, Lit(ref _sh[107], _ln[107], ((V)(16D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(0D)), ((V)(24D)), ((V)(11D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, Lit(ref _sh[108], _ln[108], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.42))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(11D)), ((V)(0D)), ((V)(1D))))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(0D)), ((V)(24.4)), ((V)(24.4)), ((V)(1.4)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#6b8fb8")), Call(cer_36, V.Undef, Lit(ref _sh[109], _ln[109], ((V)(24D))))));
InvokeSpread(o_1407, "push", new ArrBuilder().Spread(Call(apple_64, V.Undef, ((V)((-9D))), ((V)(10D)), ((V)((-6D))), ((V)("#d9363b")))).Spread(Call(orange_65, V.Undef, ((V)(8D)), ((V)(10D)), ((V)((-7D))))).Spread(Call(apple_64, V.Undef, ((V)(1D)), ((V)(10D)), ((V)(8D)), ((V)("#9fcf4a")))).Spread(Call(orange_65, V.Undef, ((V)((-11D))), ((V)(9D)), ((V)(7D)), ((V)(0.9)))).Spread(Call(apple_64, V.Undef, ((V)(2D)), ((V)(19D)), ((V)((-2D))), ((V)("#c42a30")), ((V)(0.95)))).V);
InvokeC(Arr(Arr(((V)((-2D))), ((V)(22D)), ((V)(10D))), Arr(((V)(4D)), ((V)(21D)), ((V)(11D))), Arr(((V)(10D)), ((V)(19D)), ((V)(10D)))), "forEach", ref _mc1423[119], Fn((V _arrowThis1421, int _argc1408, V _a1410, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
MC[] _mc1422 = _mc;
V a_1416 = default;
V y_1418 = default;
V r_1420 = default;
{ V _t1414 = ListOf(_a1410);
{ V _t1415 = GetIdx(_t1414, 0D);
a_1416 = _t1415; }
{ V _t1417 = GetIdx(_t1414, 1D);
y_1418 = _t1417; }
{ V _t1419 = GetIdx(_t1414, 2D);
r_1420 = _t1419; }
}
return PushC(o_1407, ref _mc1422[118], Call(arcW_18, V.Undef, ((V)(12D)), y_1418, ((V)(4D)), r_1420, r_1420, ((V)(3.2)), ((V)(3.6)), ((V)((PI_31 * (1.05 + (ToNum(a_1416) * 0.01))))), ((V)((PI_31 * 1.85))), ((V)("#f6d24a")), Lit(ref _sh[110], _ln[110], ((V)(8D)))));
}, 1, "", true));
PushC(o_1407, ref _mc1423[120], Call(cyl_14, V.Undef, ((V)((12D + (FdLibm.Cos((PI_31 * 1.05)) * 9D)))), ((V)(20D)), ((V)((4D + (FdLibm.Sin((PI_31 * 1.05)) * 9D)))), ((V)(1.1)), ((V)(4D)), ((V)("#6b4a20")), Lit(ref _sh[111], _ln[111], ((V)(6D)))));
Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis1431, int _argc1424, V i_1430, V _a1427, V _a1428, V _a1429, V[] _rest1425) => {
MC[] _mc1432 = _mc;
return PushC(o_1407, ref _mc1432[121], Call(ball_15, V.Undef, ((V)(((19D + ((ToNum(i_1430) % 3D) * 2.8)) - (GtN(i_1430, 8D) ? (-1D) : 0D)))), ((V)((6D + (System.Math.Floor((ToNum(i_1430) / 3D)) * 3D)))), ((V)((8D + ((ToNum(i_1430) % 2D) * 2.4)))), ((V)(2.1)), ((V)((NumTruthy((ToNum(i_1430) % 2D)) ? "#6b3a8a" : "#7d4a9a"))), Lit(ref _sh[112], _ln[112], ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
PushC(o_1407, ref _mc1423[122], Call(cyl_14, V.Undef, ((V)(20D)), ((V)(18D)), ((V)(9D)), ((V)(0.6)), ((V)(3D)), ((V)("#6b4a20")), Lit(ref _sh[113], _ln[113], ((V)(4D)))));
return o_1407;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[50]);
SetC(N_24, "fCake", Fn((V _arrowThis1440, int _argc1433, V S_1439, V _a1436, V _a1437, V _a1438, V[] _rest1434) => {
return Lit(ref _sh[130], _ln[130], ((V)(58D)), ((V)(50D)), Fn((V _arrowThis1448, int _argc1441, V P_1447, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1456 = _mc;
V o_1449 = default;
V fr_1450 = default;
V pk_1451 = default;
double sx_1452 = 0;
double sz_1453 = 0;
double a0_1454 = 0;
double a1_1455 = 0;
o_1449 = Arr();
fr_1450 = ((V)("#fdf3f0"));
pk_1451 = ((V)("#f6c6d2"));
InvokeC(o_1449, "push", ref _mc1456[123], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(9D)), ((V)(1.6)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, Lit(ref _sh[115], _ln[115], ((V)(16D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(1.6)), ((V)(0D)), ((V)(2.4)), ((V)(7D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, Lit(ref _sh[116], _ln[116], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.5)), ((V)(0D)), ((V)(0.65))), Arr(((V)(7D)), ((V)(0D)), ((V)(1.3))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(8.6)), ((V)(0D)), ((V)(21D)), ((V)(1.6)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, Lit(ref _sh[117], _ln[117], ((V)(24D))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(10.2)), ((V)(0D)), ((V)(21D)), ((V)(21D)), ((V)(1D)), ((V)(0.8)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[118], _ln[118], ((V)(24D))))));
InvokeC(o_1449, "push", ref _mc1456[124], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(10.2)), ((V)(0D)), ((V)(17D)), ((V)(12D)), fr_1450, Call(pt_38, V.Undef, Lit(ref _sh[119], _ln[119], ((V)(24D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(22.2)), ((V)(0D)), ((V)(11D)), ((V)(10D)), pk_1451, Call(pt_38, V.Undef, Lit(ref _sh[120], _ln[120], ((V)(20D))))));
Call(rep_39, V.Undef, ((V)(16D)), Fn((V _arrowThis1464, int _argc1457, V i_1463, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
MC[] _mc1466 = _mc;
double a_1465 = 0;
a_1465 = (((ToNum(i_1463) / 16D) * 2D) * PI_31);
PushC(o_1449, ref _mc1466[125], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1465) * 17D))), ((V)(10.2)), ((V)((FdLibm.Sin(a_1465) * 17D))), ((V)(1.4)), ((V)("#ffffff")), Lit(ref _sh[121], _ln[121], ((V)(3D)), ((V)(6D)))));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis1474, int _argc1467, V i_1473, V _a1470, V _a1471, V _a1472, V[] _rest1468) => {
MC[] _mc1476 = _mc;
double a_1475 = 0;
a_1475 = (((ToNum(i_1473) / 11D) * 2D) * PI_31);
InvokeC(o_1449, "push", ref _mc1476[126], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1475) * 11D))), ((V)(22.2)), ((V)((FdLibm.Sin(a_1475) * 11D))), ((V)(1.2)), ((V)("#fff6ea")), Lit(ref _sh[122], _ln[122], ((V)(3D)), ((V)(6D)))), Call(ball_15, V.Undef, ((V)((FdLibm.Cos((a_1475 + 0.3)) * 11.2))), ((V)((28.6 - (ToNum(i_1473) % 3D)))), ((V)((FdLibm.Sin((a_1475 + 0.3)) * 11.2))), ((V)(1D)), ((V)("#e98aa4")), Lit(ref _sh[123], _ln[123], ((V)(2.2)), ((V)(3D)), ((V)(6D)), ((V)(1D)))));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis1484, int _argc1477, V i_1483, V _a1480, V _a1481, V _a1482, V[] _rest1478) => {
double a_1485 = 0;
a_1485 = ((((ToNum(i_1483) / 8D) * 2D) * PI_31) + 0.2);
InvokeSpread(o_1449, "push", new ArrBuilder().Add(Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1485) * 14D))), ((V)(22.2)), ((V)((FdLibm.Sin(a_1485) * 14D))), ((V)(2.2)), ((V)("#ffffff")), Lit(ref _sh[124], _ln[124], ((V)(0.7)), ((V)(3D)), ((V)(8D))))).Spread(Call(straw_66, V.Undef, ((V)((FdLibm.Cos(a_1485) * 14D))), ((V)(24.6)), ((V)((FdLibm.Sin(a_1485) * 14D))), ((V)(0.7)))).V);
return default;
}, 1, "", true));
InvokeSpread(o_1449, "push", new ArrBuilder().Add(Call(ball_15, V.Undef, ((V)(0D)), ((V)(32.2)), ((V)(0D)), ((V)(3.6)), ((V)("#ffffff")), Lit(ref _sh[125], _ln[125], ((V)(0.8)), ((V)(4D)), ((V)(10D))))).Spread(Call(straw_66, V.Undef, ((V)(0D)), ((V)(37.4)), ((V)(0D)), ((V)(1.05)))).Add(Call(ball_15, V.Undef, ((V)((-4D))), ((V)(32.4)), ((V)(3D)), ((V)(1.8)), ((V)("#2c1a10")), Lit(ref _sh[126], _ln[126], ((V)(1.6)), ((V)(3D)), ((V)(6D))))).V);
sx_1452 = 26D;
sz_1453 = 14D;
a0_1454 = (PI_31 * 0.62);
a1_1455 = ((PI_31 * 0.62) + 0.75);
PushC(o_1449, ref _mc1456[127], Call(plateF_61, V.Undef, ((V)((sx_1452 - 2D))), ((V)(0D)), ((V)((sz_1453 - 3D))), ((V)(10D)), ((V)("#fbf8f2"))));
InvokeC(Arr(Arr(((V)(2.2)), ((V)(4.6)), ((V)("#efc88a"))), Arr(((V)(6.8)), ((V)(1.2)), ((V)("#c8303a"))), Arr(((V)(8D)), ((V)(1.4)), ((V)("#fff6ea"))), Arr(((V)(9.4)), ((V)(4.6)), ((V)("#efc88a"))), Arr(((V)(14D)), ((V)(1.6)), pk_1451)), "forEach", ref _mc1456[129], Fn((V _arrowThis1499, int _argc1486, V _a1488, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
MC[] _mc1500 = _mc;
V y_1494 = default;
V h_1496 = default;
V col_1498 = default;
{ V _t1492 = ListOf(_a1488);
{ V _t1493 = GetIdx(_t1492, 0D);
y_1494 = _t1493; }
{ V _t1495 = GetIdx(_t1492, 1D);
h_1496 = _t1495; }
{ V _t1497 = GetIdx(_t1492, 2D);
col_1498 = _t1497; }
}
return PushC(o_1449, ref _mc1500[128], Call(arcW_18, V.Undef, ((V)((sx_1452 + 7D))), y_1494, ((V)((sz_1453 - 8D))), ((V)(13D)), ((V)(13D)), ((V)(13D)), h_1496, ((V)(a0_1454)), ((V)(a1_1455)), col_1498, Call(pt_38, V.Undef, Lit(ref _sh[127], _ln[127], ((V)(4D))))));
}, 1, "", true));
InvokeC(o_1449, "push", ref _mc1456[130], Call(cyl_14, V.Undef, ((V)((sx_1452 + 6D))), ((V)(2.2)), ((V)((sz_1453 + 5D))), ((V)(0.7)), ((V)(0.6)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[128], _ln[128], ((V)(4D))))), Call(box_12, V.Undef, ((V)((sx_1452 + 6D))), ((V)(2.2)), ((V)((sz_1453 + 1D))), ((V)(1.4)), ((V)(0.5)), ((V)(9D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[129], _ln[129], ((V)(0.4))))));
return o_1449;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[51]);
donut_67 = Fn((V _arrowThis1513, int _argc1501, V o_1507, V x_1508, V y_1509, V z_1510, V[] _rest1502) => {
MC[] _mc1514 = _mc;
V ic_1511 = default;
V seed_1512 = default;
ic_1511 = (_argc1501 > 4 ? _rest1502[0] : V.Undef);
seed_1512 = (_argc1501 > 5 ? _rest1502[1] : V.Undef);
InvokeC(o_1507, "push", ref _mc1514[131], Call(arcW_18, V.Undef, x_1508, y_1509, z_1510, ((V)(7.4)), ((V)(7.4)), ((V)(4D)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#c98a46")), Call(pt_38, V.Undef, Lit(ref _sh[131], _ln[131], ((V)(18D))))), Call(arcW_18, V.Undef, x_1508, Add(y_1509, ((V)(1.2))), z_1510, ((V)(8.2)), ((V)(8.2)), ((V)(5.6)), ((V)(2.6)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d9a35a")), Call(pt_38, V.Undef, Lit(ref _sh[132], _ln[132], ((V)(18D))))), Call(arcW_18, V.Undef, x_1508, Add(y_1509, ((V)(3.8))), z_1510, ((V)(8D)), ((V)(8D)), ((V)(5.4)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_31))), ic_1511, Call(pt_38, V.Undef, Lit(ref _sh[133], _ln[133], ((V)(18D))))));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1522, int _argc1515, V i_1521, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
MC[] _mc1524 = _mc;
V a_1523 = default;
a_1523 = Add(((V)((((ToNum(i_1521) / 4D) * 2D) * PI_31))), seed_1512);
PushC(o_1507, ref _mc1524[132], Call(ball_15, V.Undef, Add(x_1508, ((V)((FdLibm.Cos(ToNum(a_1523)) * 8D)))), Add(y_1509, ((V)(3.4))), Add(z_1510, ((V)((FdLibm.Sin(ToNum(a_1523)) * 8D)))), ((V)(1.2)), ic_1511, Lit(ref _sh[134], _ln[134], ((V)(1.4)), ((V)(3D)), ((V)(6D)), ((V)(1D)))));
return default;
}, 1, "", true));
Call(sprinkles_63, V.Undef, o_1507, x_1508, Add(y_1509, ((V)(5.3))), z_1510, ((V)(7D)), ((V)(9D)), ((V)(JsStrBuf.Begin().S("d").V(seed_1512).V(x_1508).End())));
return default;
}, 6, "", true);
SetC(N_24, "fDonuts", Fn((V _arrowThis1532, int _argc1525, V S_1531, V _a1528, V _a1529, V _a1530, V[] _rest1526) => {
return Lit(ref _sh[135], _ln[135], ((V)(56D)), ((V)(50D)), Fn((V _arrowThis1540, int _argc1533, V P_1539, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
V o_1541 = default;
o_1541 = Arr(Call(plateF_61, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(24D))));
Call(donut_67, V.Undef, o_1541, ((V)((-9D))), ((V)(2.2)), ((V)((-4D))), ((V)("#f6a8c4")), ((V)(1D)));
Call(donut_67, V.Undef, o_1541, ((V)(9D)), ((V)(2.2)), ((V)((-5D))), ((V)("#6b3a22")), ((V)(2D)));
Call(donut_67, V.Undef, o_1541, ((V)(0D)), ((V)(2.2)), ((V)(9D)), ((V)("#fff6ea")), ((V)(3D)));
Call(donut_67, V.Undef, o_1541, ((V)(1D)), ((V)(7.6)), ((V)((-1D))), ((V)("#f6a8c4")), ((V)(4D)));
return o_1541;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[52]);
cupcake_68 = Fn((V _arrowThis1554, int _argc1542, V o_1548, V x_1549, V z_1550, V liner_1551, V[] _rest1543) => {
MC[] _mc1555 = _mc;
V frost_1552 = default;
V seed_1553 = default;
frost_1552 = (_argc1542 > 4 ? _rest1543[0] : V.Undef);
seed_1553 = (_argc1542 > 5 ? _rest1543[1] : V.Undef);
PushC(o_1548, ref _mc1555[133], Call(cyl_14, V.Undef, x_1549, ((V)(2.2)), z_1550, ((V)(5.4)), ((V)(7D)), liner_1551, Call(pt_38, V.Undef, Lit(ref _sh[136], _ln[136], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.78))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))))));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis1563, int _argc1556, V i_1562, V _a1559, V _a1560, V _a1561, V[] _rest1557) => {
MC[] _mc1565 = _mc;
double a_1564 = 0;
a_1564 = (((ToNum(i_1562) / 8D) * 2D) * PI_31);
PushC(o_1548, ref _mc1565[134], Call(box_12, V.Undef, Add(x_1549, ((V)((FdLibm.Cos(a_1564) * 4.9)))), ((V)(2.4)), Add(z_1550, ((V)((FdLibm.Sin(a_1564) * 4.9)))), ((V)(0.6)), ((V)(6.6)), ((V)(0.6)), Call(shade_21, V.Undef, liner_1551, ((V)(0.8))), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(1D)))));
return default;
}, 1, "", true));
Invoke(o_1548, "push", Call(ball_15, V.Undef, x_1549, ((V)(7.4)), z_1550, ((V)(6.2)), ((V)("#e0a85a")), Lit(ref _sh[138], _ln[138], ((V)(0.45)), ((V)(3D)), ((V)(14D)))), Call(ball_15, V.Undef, x_1549, ((V)(9D)), z_1550, ((V)(6D)), frost_1552, Lit(ref _sh[139], _ln[139], ((V)(0.5)), ((V)(4D)), ((V)(14D)))), Call(ball_15, V.Undef, x_1549, ((V)(12.6)), z_1550, ((V)(4.6)), frost_1552, Lit(ref _sh[140], _ln[140], ((V)(0.55)), ((V)(4D)), ((V)(12D)))), Call(ball_15, V.Undef, x_1549, ((V)(15.6)), z_1550, ((V)(3D)), frost_1552, Lit(ref _sh[141], _ln[141], ((V)(0.6)), ((V)(3D)), ((V)(10D)))), Call(ball_15, V.Undef, x_1549, ((V)(18.2)), z_1550, ((V)(1.4)), frost_1552, Lit(ref _sh[142], _ln[142], ((V)(3D)), ((V)(8D)))));
InvokeC(o_1548, "push", ref _mc1555[135], Call(ball_15, V.Undef, Add(x_1549, ((V)(0.8))), ((V)(19.2)), z_1550, ((V)(2D)), ((V)("#c8243a")), Lit(ref _sh[143], _ln[143], ((V)(4D)), ((V)(10D)))), Call(cyl_14, V.Undef, Add(x_1549, ((V)(1.2))), ((V)(23D)), z_1550, ((V)(0.4)), ((V)(3D)), ((V)("#5a3a20")), Lit(ref _sh[144], _ln[144], ((V)(4D)))));
Call(sprinkles_63, V.Undef, o_1548, x_1549, ((V)(13.6)), z_1550, ((V)(5D)), ((V)(6D)), ((V)(JsStrBuf.Begin().S("c").V(seed_1553).End())));
return default;
}, 6, "", true);
SetC(N_24, "fCupcakes", Fn((V _arrowThis1573, int _argc1566, V S_1572, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
return Lit(ref _sh[145], _ln[145], ((V)(56D)), ((V)(50D)), Fn((V _arrowThis1581, int _argc1574, V P_1580, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
V o_1582 = default;
o_1582 = Arr(Call(plateF_61, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(24D))));
Call(cupcake_68, V.Undef, o_1582, ((V)((-10D))), ((V)((-4D))), ((V)("#6ac8ff")), ((V)("#fff2f6")), ((V)(1D)));
Call(cupcake_68, V.Undef, o_1582, ((V)(10D)), ((V)((-5D))), ((V)("#ffd66b")), ((V)("#f6a8c4")), ((V)(2D)));
Call(cupcake_68, V.Undef, o_1582, ((V)(0D)), ((V)(9D)), ((V)("#a6f06a")), ((V)("#c9a6f0")), ((V)(3D)));
return o_1582;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[53]);
cookie_69 = Fn((V _arrowThis1594, int _argc1583, V o_1589, V x_1590, V y_1591, V z_1592, V[] _rest1584) => {
MC[] _mc1597 = _mc;
V c0_1595 = default;
V ch_1596 = default;
V dark_1593 = default;
dark_1593 = (_argc1583 > 4 ? _rest1584[0] : V.Undef);
c0_1595 = ((V)((Truthy(dark_1593) ? "#6b3a22" : "#c98a46")));
ch_1596 = ((V)((Truthy(dark_1593) ? "#f4e2b8" : "#3a2010")));
PushC(o_1589, ref _mc1597[136], Call(cyl_14, V.Undef, x_1590, y_1591, z_1592, ((V)(6.4)), ((V)(1.8)), c0_1595, Call(pt_38, V.Undef, Lit(ref _sh[146], _ln[146], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(0.9)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.9))))))));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1605, int _argc1598, V i_1604, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
MC[] _mc1607 = _mc;
V a_1606 = default;
a_1606 = Add(((V)((ToNum(i_1604) * 1.7))), x_1590);
PushC(o_1589, ref _mc1607[137], Call(ball_15, V.Undef, Add(x_1590, ((V)((FdLibm.Cos(ToNum(a_1606)) * 3.4)))), Add(y_1591, ((V)(1.5))), Add(z_1592, ((V)((FdLibm.Sin(ToNum(a_1606)) * 3.4)))), ((V)(1.1)), ch_1596, Lit(ref _sh[147], _ln[147], ((V)(0.6)), ((V)(3D)), ((V)(6D)), ((V)(1D)))));
return default;
}, 1, "", true));
return default;
}, 5, "", true);
SetC(N_24, "fCookies", Fn((V _arrowThis1615, int _argc1608, V S_1614, V _a1611, V _a1612, V _a1613, V[] _rest1609) => {
return Lit(ref _sh[151], _ln[151], ((V)(56D)), ((V)(48D)), Fn((V _arrowThis1623, int _argc1616, V P_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
MC[] _mc1641 = _mc;
V o_1624 = default;
o_1624 = Arr(Call(plateF_61, V.Undef, ((V)((-4D))), ((V)(0D)), ((V)(2D)), ((V)(20D))));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1632, int _argc1625, V i_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
return Call(cookie_69, V.Undef, o_1624, ((V)(((-10D) + ((ToNum(i_1631) % 2D) * 0.8)))), ((V)((2.2 + (ToNum(i_1631) * 1.9)))), ((V)((-2D))), (SEqN(i_1631, 2D) ? V.True : V.False));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(2D)), Fn((V _arrowThis1640, int _argc1633, V i_1639, V _a1636, V _a1637, V _a1638, V[] _rest1634) => {
return Call(cookie_69, V.Undef, o_1624, ((V)(4D)), ((V)((2.2 + (ToNum(i_1639) * 1.9)))), ((V)((-5D))), (SEqN(i_1639, 1D) ? V.True : V.False));
}, 1, "", true));
Call(cookie_69, V.Undef, o_1624, ((V)(0D)), ((V)(2.2)), ((V)(10D)), (false ? V.True : V.False));
InvokeC(o_1624, "push", ref _mc1641[138], Call(cyl_14, V.Undef, ((V)(18D)), ((V)(0D)), ((V)((-2D))), ((V)(5D)), ((V)(18D)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[148], _ln[148], ((V)(16D)), ((V)(0.32))))), Call(cyl_14, V.Undef, ((V)(18D)), ((V)(0.4)), ((V)((-2D))), ((V)(4.5)), ((V)(13D)), ((V)("#fffdf6")), Lit(ref _sh[149], _ln[149], ((V)(16D)))), Call(cyl_14, V.Undef, ((V)(18D)), ((V)(13.4)), ((V)((-2D))), ((V)(4.3)), ((V)(0.4)), ((V)("#ffffff")), Lit(ref _sh[150], _ln[150], ((V)(14D)))));
return o_1624;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[54]);
SetC(N_24, "fPizza", Fn((V _arrowThis1649, int _argc1642, V S_1648, V _a1645, V _a1646, V _a1647, V[] _rest1643) => {
return Lit(ref _sh[162], _ln[162], ((V)(70D)), ((V)(54D)), Fn((V _arrowThis1657, int _argc1650, V P_1656, V _a1653, V _a1654, V _a1655, V[] _rest1651) => {
MC[] _mc1659 = _mc;
V o_1658 = default;
o_1658 = Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(25D)), ((V)(2.4)), ((V)("#c8925a")), Call(wd_35, V.Undef, Lit(ref _sh[152], _ln[152], ((V)(26D))))), Call(box_12, V.Undef, ((V)(30D)), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(2.4)), ((V)(8D)), ((V)("#c8925a")), Call(wd_35, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(3D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(21D)), ((V)(1.4)), ((V)("#e8c07a")), Lit(ref _sh[154], _ln[154], ((V)(26D)))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(2.4)), ((V)(0D)), ((V)(21.6)), ((V)(21.6)), ((V)(3.6)), ((V)(3.4)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d6974a")), Call(pt_38, V.Undef, Lit(ref _sh[155], _ln[155], ((V)(26D))))));
InvokeC(o_1658, "push", ref _mc1659[139], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(3.8)), ((V)(0D)), ((V)(18.2)), ((V)(0.5)), ((V)("#d9483b")), Lit(ref _sh[156], _ln[156], ((V)(24D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(4.3)), ((V)(0D)), ((V)(17.6)), ((V)(0.6)), ((V)("#f8d872")), Call(pt_38, V.Undef, Lit(ref _sh[157], _ln[157], ((V)(24D))))));
InvokeC(Arr(Arr(((V)((-8D))), ((V)((-6D)))), Arr(((V)(6D)), ((V)((-9D)))), Arr(((V)(10D)), ((V)(3D))), Arr(((V)((-2D))), ((V)(8D))), Arr(((V)((-11D))), ((V)(5D))), Arr(((V)(2D)), ((V)((-1D)))), Arr(((V)(12D)), ((V)((-4D)))), Arr(((V)((-5D))), ((V)((-12D))))), "forEach", ref _mc1659[141], Fn((V _arrowThis1671, int _argc1660, V _a1662, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
MC[] _mc1672 = _mc;
V x_1668 = default;
V z_1670 = default;
{ V _t1666 = ListOf(_a1662);
{ V _t1667 = GetIdx(_t1666, 0D);
x_1668 = _t1667; }
{ V _t1669 = GetIdx(_t1666, 1D);
z_1670 = _t1669; }
}
return PushC(o_1658, ref _mc1672[140], Call(cyl_14, V.Undef, x_1668, ((V)(4.9)), z_1670, ((V)(2.8)), ((V)(0.6)), ((V)("#b8382e")), Call(pt_38, V.Undef, Lit(ref _sh[158], _ln[158], ((V)(12D))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-4D))), ((V)((-3D)))), Arr(((V)(8D)), ((V)(7D))), Arr(((V)((-12D))), ((V)((-2D)))), Arr(((V)(4D)), ((V)(12D)))), "forEach", ref _mc1659[143], Fn((V _arrowThis1685, int _argc1673, V _a1675, V i_1679, V _a1677, V _a1678, V[] _rest1674) => {
MC[] _mc1686 = _mc;
V x_1682 = default;
V z_1684 = default;
{ V _t1680 = ListOf(_a1675);
{ V _t1681 = GetIdx(_t1680, 0D);
x_1682 = _t1681; }
{ V _t1683 = GetIdx(_t1680, 1D);
z_1684 = _t1683; }
}
return PushC(o_1658, ref _mc1686[142], Call(ball_15, V.Undef, x_1682, ((V)(5D)), z_1684, ((V)(1.8)), ((V)("#3f8a3a")), Lit(ref _sh[159], _ln[159], ((V)(1.5)), ((V)(0.25)), ((V)(2D)), ((V)(8D)), i_1679)));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)((-14D)))), Arr(((V)((-14D))), ((V)(9D)))), "forEach", ref _mc1659[145], Fn((V _arrowThis1698, int _argc1687, V _a1689, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
MC[] _mc1699 = _mc;
V x_1695 = default;
V z_1697 = default;
{ V _t1693 = ListOf(_a1689);
{ V _t1694 = GetIdx(_t1693, 0D);
x_1695 = _t1694; }
{ V _t1696 = GetIdx(_t1693, 1D);
z_1697 = _t1696; }
}
return PushC(o_1658, ref _mc1699[144], Call(ball_15, V.Undef, x_1695, ((V)(4.8)), z_1697, ((V)(1.6)), ((V)("#3a3a3a")), Lit(ref _sh[160], _ln[160], ((V)(0.4)), ((V)(2D)), ((V)(8D)))));
}, 1, "", true));
return o_1658;
return default;
}, 1, "build", true), Fn((V _arrowThis1707, int _argc1700, V c_1706, V _a1703, V _a1704, V _a1705, V[] _rest1701) => {
MC[] _mc1719 = _mc;
IC[] _ic1709 = _ic;
JsStrBuf f_1708 = null;
f_1708 = new JsStrBuf(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_1706, "p", ref _ic1709[55]), ((V)(4.95)))).S("\">").End());
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _mc1719[146], Fn((V _arrowThis1717, int _argc1710, V i_1716, V _a1713, V _a1714, V _a1715, V[] _rest1711) => {
double a_1718 = 0;
a_1718 = ((ToNum(i_1716) * PI_31) / 4D);
f_1708.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos(a_1718) * 18D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((FdLibm.Sin(a_1718) * 18D))))).S("L").V(Call(f1_23, V.Undef, ((V)(((-FdLibm.Cos(a_1718)) * 18D))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((-FdLibm.Sin(a_1718)) * 18D))))).S("\" stroke=\"#c98a3a\" stroke-width=\"0.6\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
f_1708.S("</g>");
return Lit(ref _sh[161], _ln[161], ((V)(JsStrBuf.Begin().S(f_1708.Str).V(Call(steam_51, V.Undef, c_1706, ((V)((-3D))), ((V)(6D)), ((V)(0D)), ((V)(0.7)), ((V)(3D)))).End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic528[56]);
arcPoly_70 = Fn((V _arrowThis1737, int _argc1720, V x_1726, V y_1727, V z_1728, V R_1729, V[] _rest1721) => {
V pts_1738 = default;
V th_1730 = default;
V a0_1731 = default;
V a1_1732 = default;
V h_1733 = default;
V sc0_1734 = default;
V col_1735 = default;
V o_1736 = default;
th_1730 = (_argc1720 > 4 ? _rest1721[0] : V.Undef);
a0_1731 = (_argc1720 > 5 ? _rest1721[1] : V.Undef);
a1_1732 = (_argc1720 > 6 ? _rest1721[2] : V.Undef);
h_1733 = (_argc1720 > 7 ? _rest1721[3] : V.Undef);
sc0_1734 = (_argc1720 > 8 ? _rest1721[4] : V.Undef);
col_1735 = (_argc1720 > 9 ? _rest1721[5] : V.Undef);
o_1736 = (_argc1720 > 10 ? _rest1721[6] : V.Undef);
pts_1738 = Arr();
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis1746, int _argc1739, V i_1745, V _a1742, V _a1743, V _a1744, V[] _rest1740) => {
MC[] _mc1748 = _mc;
V t_1747 = default;
t_1747 = Add(a0_1731, ((V)((((ToNum(a1_1732) - ToNum(a0_1731)) * ToNum(i_1745)) / 4D))));
PushC(pts_1738, ref _mc1748[147], Arr(((V)((ToNum(R_1729) * FdLibm.Cos(ToNum(t_1747))))), ((V)((ToNum(R_1729) * FdLibm.Sin(ToNum(t_1747)))))));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis1756, int _argc1749, V i_1755, V _a1752, V _a1753, V _a1754, V[] _rest1750) => {
MC[] _mc1758 = _mc;
double t_1757 = 0;
t_1757 = (ToNum(a1_1732) - (((ToNum(a1_1732) - ToNum(a0_1731)) * ToNum(i_1755)) / 4D));
PushC(pts_1738, ref _mc1758[148], Arr(((V)(((ToNum(R_1729) - ToNum(th_1730)) * FdLibm.Cos(t_1757)))), ((V)(((ToNum(R_1729) - ToNum(th_1730)) * FdLibm.Sin(t_1757))))));
return default;
}, 1, "", true));
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[163], _ln[163], ((V)("y")), ((V)("poly")), Arr(x_1726, z_1728), pts_1738, Arr(Arr(y_1727, ((V)(0D)), sc0_1734), Arr(Add(y_1727, h_1733), ((V)(0D)), ((V)(1D)))), col_1735, ((V)("paint"))), (o_1736 is var _t1759 && Truthy(_t1759) ? _t1759 : NewObj(0).V)));
return default;
}, 11, "", true);
bucket_71 = Fn((V _arrowThis1773, int _argc1760, V o_1766, V x_1767, V y_1768, V z_1769, V[] _rest1761) => {
MC[] _mc1783 = _mc;
V R_1770 = default;
V h_1771 = default;
V seed_1772 = default;
R_1770 = (_argc1760 > 4 ? _rest1761[0] : V.Undef);
h_1771 = (_argc1760 > 5 ? _rest1761[1] : V.Undef);
seed_1772 = (_argc1760 > 6 ? _rest1761[2] : V.Undef);
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis1781, int _argc1774, V i_1780, V _a1777, V _a1778, V _a1779, V[] _rest1775) => {
MC[] _mc1782 = _mc;
return PushC(o_1766, ref _mc1782[149], Call(arcPoly_70, V.Undef, x_1767, y_1768, z_1769, R_1770, ((V)(1.2)), ((V)((((ToNum(i_1780) / 14D) * 2D) * PI_31))), ((V)((((ToNum(Add(i_1780, ((V)(1D)))) / 14D) * 2D) * PI_31))), h_1771, ((V)(0.74)), ((V)((NumTruthy((ToNum(i_1780) % 2D)) ? "#ffffff" : "#d9363b")))));
}, 1, "", true));
InvokeC(o_1766, "push", ref _mc1783[150], Call(cyl_14, V.Undef, x_1767, Add(y_1768, ((V)(0.2))), z_1769, ((V)((ToNum(R_1770) - 1.1))), ((V)((ToNum(h_1771) - 0.6))), ((V)("#f8e8b8")), Lit(ref _sh[164], _ln[164], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.74))), Arr(((V)((ToNum(h_1771) - 0.6))), ((V)(0D)), ((V)(1D)))))), Call(arcW_18, V.Undef, x_1767, ((V)((ToNum(Add(y_1768, h_1771)) - 2.4))), z_1769, Add(R_1770, ((V)(0.5))), Add(R_1770, ((V)(0.5))), ((V)(1.6)), ((V)(2.4)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d9363b")), Call(pt_38, V.Undef, Lit(ref _sh[165], _ln[165], ((V)(22D))))));
Call(heap_60, V.Undef, o_1766, x_1767, Add(y_1768, h_1771), z_1769, ((V)((ToNum(R_1770) * 0.92))), ((V)((ToNum(R_1770) * 0.92))), ((V)((ToNum(R_1770) * 0.42))), ((V)(22D)), seed_1772, ((V)(0.9)));
return default;
}, 7, "", true);
SetC(N_24, "popBucket", Fn((V _arrowThis1791, int _argc1784, V S_1790, V _a1787, V _a1788, V _a1789, V[] _rest1785) => {
return Lit(ref _sh[168], _ln[168], ((V)(56D)), ((V)(46D)), Fn((V _arrowThis1799, int _argc1792, V P_1798, V _a1795, V _a1796, V _a1797, V[] _rest1793) => {
MC[] _mc1817 = _mc;
IC[] _ic1801 = _ic;
V o_1800 = default;
o_1800 = Arr();
Call(bucket_71, V.Undef, o_1800, ((V)((-6D))), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(24D)), ((V)(JsStrBuf.Begin().S("pb").V(GetC(S_1790, "nm", ref _ic1801[57])).End())));
InvokeC(Arr(Arr(((V)(14D)), ((V)(10D)), ((V)(0.4))), Arr(((V)(20D)), ((V)(2D)), ((V)((-0.3))))), "forEach", ref _mc1817[152], Fn((V _arrowThis1815, int _argc1802, V _a1804, V _a1805, V _a1806, V _a1807, V[] _rest1803) => {
MC[] _mc1816 = _mc;
V x_1810 = default;
V z_1812 = default;
V yw_1814 = default;
{ V _t1808 = ListOf(_a1804);
{ V _t1809 = GetIdx(_t1808, 0D);
x_1810 = _t1809; }
{ V _t1811 = GetIdx(_t1808, 1D);
z_1812 = _t1811; }
{ V _t1813 = GetIdx(_t1808, 2D);
yw_1814 = _t1813; }
}
return InvokeC(o_1800, "push", ref _mc1816[151], Call(box_12, V.Undef, x_1810, ((V)(0D)), z_1812, ((V)(16D)), ((V)(0.6)), ((V)(7D)), ((V)("#f2932c")), Lit(ref _sh[166], _ln[166], yw_1814, ((V)(0.6)))), Call(box_12, V.Undef, ((V)((ToNum(x_1810) - 4D))), ((V)(0.6)), z_1812, ((V)(0.6)), ((V)(0.2)), ((V)(6.6)), ((V)("#ffffff")), Lit(ref _sh[167], _ln[167], yw_1814, ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis1825, int _argc1818, V i_1824, V _a1821, V _a1822, V _a1823, V[] _rest1819) => {
return InvokeSpread(o_1800, "push", new ArrBuilder().Spread(Call(kern_59, V.Undef, ((V)((8D + (ToNum(i_1824) * 3.2)))), ((V)(1.2)), ((V)((14D - (ToNum(i_1824) * 1.6)))), ((V)(0.9)), i_1824)).V);
}, 1, "", true));
return o_1800;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[58]);
SetC(N_24, "candyBox", Fn((V _arrowThis1833, int _argc1826, V S_1832, V _a1829, V _a1830, V _a1831, V[] _rest1827) => {
return Lit(ref _sh[178], _ln[178], ((V)(66D)), ((V)(44D)), Fn((V _arrowThis1841, int _argc1834, V P_1840, V _a1837, V _a1838, V _a1839, V[] _rest1835) => {
MC[] _mc1867 = _mc;
V o_1842 = default;
V CC_1843 = default;
o_1842 = Arr(Call(box_12, V.Undef, ((V)((-10D))), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(9D)), ((V)(20D)), ((V)("#d9363b")), Call(pt_38, V.Undef, Lit(ref _sh[169], _ln[169], ((V)(1D))))), Call(slab_16, V.Undef, ((V)((-10D))), ((V)(9D)), ((V)((-9.6))), ((V)(30D)), ((V)(11D)), ((V)(0.8)), ((V)("#f2c94c")), Call(pt_38, V.Undef, Lit(ref _sh[170], _ln[170], ((V)(0.6))))), Call(slab_16, V.Undef, ((V)((-10D))), ((V)(2D)), ((V)(10.2)), ((V)(26D)), ((V)(4.4)), ((V)(0.4)), ((V)("#f2c94c")), Lit(ref _sh[171], _ln[171], ((V)(1D)), ((V)(1D)))));
CC_1843 = Arr(((V)("#d9363b")), ((V)("#f2c94c")), ((V)("#3f7fc8")), ((V)("#4f9a4a")), ((V)("#ff9d4a")), ((V)("#8a4f2c")));
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis1851, int _argc1844, V i_1850, V _a1847, V _a1848, V _a1849, V[] _rest1845) => {
MC[] _mc1852 = _mc;
return PushC(o_1842, ref _mc1852[153], Call(ball_15, V.Undef, ((V)(((-21D) + ((ToNum(i_1850) % 7D) * 3.6)))), ((V)(9D)), ((V)((((-6D) + (System.Math.Floor((ToNum(i_1850) / 7D)) * 5D)) + (ToNum(i_1850) % 2D)))), ((V)(1.9)), GetIdx(CC_1843, (ToNum(i_1850) % 6D)), Lit(ref _sh[172], _ln[172], ((V)(0.5)), ((V)(3D)), ((V)(10D)))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(8D)), ((V)(12D))), Arr(((V)(11D)), ((V)(8D))), Arr(((V)(4D)), ((V)(16D)))), "forEach", ref _mc1867[155], Fn((V _arrowThis1865, int _argc1853, V _a1855, V i_1859, V _a1857, V _a1858, V[] _rest1854) => {
MC[] _mc1866 = _mc;
V x_1862 = default;
V z_1864 = default;
{ V _t1860 = ListOf(_a1855);
{ V _t1861 = GetIdx(_t1860, 0D);
x_1862 = _t1861; }
{ V _t1863 = GetIdx(_t1860, 1D);
z_1864 = _t1863; }
}
return PushC(o_1842, ref _mc1866[154], Call(ball_15, V.Undef, x_1862, ((V)(0D)), z_1864, ((V)(1.9)), GetIdx(CC_1843, (ToNum(Add(i_1859, ((V)(2D)))) % 6D)), Lit(ref _sh[173], _ln[173], ((V)(0.5)), ((V)(3D)), ((V)(10D)))));
}, 2, "", true));
InvokeC(o_1842, "push", ref _mc1867[156], Call(box_12, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(0D)), ((V)(24D)), ((V)(0.8)), ((V)(9D)), ((V)("#f4f1ea")), Lit(ref _sh[174], _ln[174], ((V)(1D)))), Call(box_12, V.Undef, ((V)(16.5)), ((V)(0.8)), ((V)(0.4)), ((V)(8D)), ((V)(0.3)), ((V)(5D)), ((V)("#e2554a")), Lit(ref _sh[175], _ln[175], ((V)(1D)), ((V)(0.85)))), Call(box_12, V.Undef, ((V)(27.5)), ((V)(0.8)), ((V)(0.4)), ((V)(8D)), ((V)(0.3)), ((V)(5D)), ((V)("#4fc8e0")), Lit(ref _sh[176], _ln[176], ((V)(1D)), ((V)(0.85)))), Call(box_12, V.Undef, ((V)(22D)), ((V)(0.8)), ((V)((-6D))), ((V)(24D)), ((V)(0.6)), ((V)(2D)), ((V)("#f4f1ea")), Lit(ref _sh[177], _ln[177], ((V)(0.4)))));
return o_1842;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[59]);
SetC(N_24, "cereal", Fn((V _arrowThis1875, int _argc1868, V S_1874, V _a1871, V _a1872, V _a1873, V[] _rest1869) => {
return Lit(ref _sh[192], _ln[192], ((V)(66D)), ((V)(50D)), Fn((V _arrowThis1883, int _argc1876, V P_1882, V _a1879, V _a1880, V _a1881, V[] _rest1877) => {
MC[] _mc1895 = _mc;
V o_1884 = default;
o_1884 = Arr(Call(box_12, V.Undef, ((V)((-16D))), ((V)(0D)), ((V)((-4D))), ((V)(24D)), ((V)(36D)), ((V)(10D)), ((V)("#f2c14a")), Call(pt_38, V.Undef, Lit(ref _sh[179], _ln[179], ((V)(1D))))), Call(slab_16, V.Undef, ((V)((-16D))), ((V)(25D)), ((V)(1.2)), ((V)(22D)), ((V)(7D)), ((V)(0.4)), ((V)("#d9483b")), Lit(ref _sh[180], _ln[180], ((V)(1D)), ((V)(1D)))), Call(disc_19, V.Undef, ((V)((-16D))), ((V)(13D)), ((V)(1.2)), ((V)(7D)), ((V)(0.4)), ((V)("#ffffff")), Lit(ref _sh[181], _ln[181], ((V)(1D)))));
InvokeC(Arr(((V)("#ff6ad5")), ((V)("#6ac8ff")), ((V)("#a6f06a")), ((V)("#ff9d4a"))), "forEach", ref _mc1895[158], Fn((V _arrowThis1893, int _argc1885, V cc_1891, V i_1892, V _a1889, V _a1890, V[] _rest1886) => {
MC[] _mc1894 = _mc;
return PushC(o_1884, ref _mc1894[157], Call(disc_19, V.Undef, ((V)(((-19D) + ((ToNum(i_1892) % 2D) * 6D)))), ((V)((11D + (System.Math.Floor((ToNum(i_1892) / 2D)) * 4D)))), ((V)(1.7)), ((V)(1.6)), ((V)(0.3)), cc_1891, Lit(ref _sh[182], _ln[182], ((V)(1D)))));
}, 2, "", true));
InvokeC(o_1884, "push", ref _mc1895[159], Call(cyl_14, V.Undef, ((V)((-4D))), ((V)(0D)), ((V)(16D)), ((V)(10D)), ((V)(6D)), ((V)("#6ac8ff")), Call(cer_36, V.Undef, Lit(ref _sh[183], _ln[183], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)((-4D))), ((V)(5.4)), ((V)(16D)), ((V)(9.2)), ((V)(0.6)), ((V)("#fffdf6")), Lit(ref _sh[184], _ln[184], ((V)(20D)))));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis1903, int _argc1896, V i_1902, V _a1899, V _a1900, V _a1901, V[] _rest1897) => {
MC[] _mc1906 = _mc;
double a_1904 = 0;
double r_1905 = 0;
a_1904 = (ToNum(i_1902) * 2.3);
r_1905 = (2D + ((ToNum(i_1902) % 4D) * 1.6));
PushC(o_1884, ref _mc1906[160], Call(arcW_18, V.Undef, ((V)(((-4D) + (FdLibm.Cos(a_1904) * r_1905)))), ((V)(6D)), ((V)((16D + (FdLibm.Sin(a_1904) * r_1905)))), ((V)(1.7)), ((V)(1.7)), ((V)(0.9)), ((V)(0.9)), ((V)(0D)), ((V)((2D * PI_31))), GetIdx(Arr(((V)("#ff6ad5")), ((V)("#ffd66b")), ((V)("#a6f06a")), ((V)("#ff9d4a"))), (ToNum(i_1902) % 4D)), Call(pt_38, V.Undef, Lit(ref _sh[185], _ln[185], ((V)(8D))))));
return default;
}, 1, "", true));
InvokeC(o_1884, "push", ref _mc1895[161], Call(box_12, V.Undef, ((V)(5D)), ((V)(6.4)), ((V)(18D)), ((V)(12D)), ((V)(0.6)), ((V)(1.4)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[186], _ln[186], ((V)((-0.5))), ((V)(0.5))))), Call(ball_15, V.Undef, ((V)((-1D))), ((V)(6D)), ((V)(19D)), ((V)(2D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[187], _ln[187], ((V)(0.35)), ((V)(2D)), ((V)(8D))))));
InvokeC(o_1884, "push", ref _mc1895[162], Call(cyl_14, V.Undef, ((V)(16D)), ((V)(0D)), ((V)((-2D))), ((V)(5.4)), ((V)(18D)), ((V)("#7ad08a")), Lit(ref _sh[188], _ln[188], ((V)(16D)), ((V)(0.85)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.5)))))), Call(cyl_14, V.Undef, ((V)(16D)), ((V)(18D)), ((V)((-2D))), ((V)(2D)), ((V)(3D)), ((V)("#ffffff")), Lit(ref _sh[189], _ln[189], ((V)(10D)))), Call(box_12, V.Undef, ((V)(18D)), ((V)(20D)), ((V)((-2D))), ((V)(5D)), ((V)(1.4)), ((V)(1.6)), ((V)("#ffffff")), Lit(ref _sh[190], _ln[190], ((V)(0.6)))), Call(slab_16, V.Undef, ((V)(16D)), ((V)(5D)), ((V)(3.4)), ((V)(6D)), ((V)(7D)), ((V)(0.3)), ((V)("#ffffff")), Lit(ref _sh[191], _ln[191], ((V)(1D)), ((V)(1D)))));
return o_1884;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic528[60]);
SetC(N_24, "microPop", Fn((V _arrowThis1914, int _argc1907, V S_1913, V _a1910, V _a1911, V _a1912, V[] _rest1908) => {
return Lit(ref _sh[205], _ln[205], ((V)(60D)), ((V)(54D)), Fn((V _arrowThis1922, int _argc1915, V P_1921, V _a1918, V _a1919, V _a1920, V[] _rest1916) => {
MC[] _mc1944 = _mc;
V o_1923 = default;
V wdc_1924 = default;
o_1923 = Arr();
wdc_1924 = ((V)("#b98a58"));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis1932, int _argc1925, V i_1931, V _a1928, V _a1929, V _a1930, V[] _rest1926) => {
MC[] _mc1934 = _mc;
double a_1933 = 0;
a_1933 = ((((ToNum(i_1931) / 3D) * 2D) * PI_31) + 0.5);
PushC(o_1923, ref _mc1934[163], Call(cyl_14, V.Undef, ((V)((FdLibm.Cos(a_1933) * 13D))), ((V)(0D)), ((V)((FdLibm.Sin(a_1933) * 13D))), ((V)(1.8)), ((V)(38D)), wdc_1924, Call(wd_35, V.Undef, Lit(ref _sh[193], _ln[193], ((V)(8D))))));
return default;
}, 1, "", true));
Invoke(o_1923, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(0D)), ((V)(19D)), ((V)(4D)), wdc_1924, Call(wd_35, V.Undef, Lit(ref _sh[194], _ln[194], ((V)(20D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(0D)), ((V)(44D)), ((V)(26D)), ((V)(30D)), ((V)("#ece8e0")), Call(pt_38, V.Undef, Lit(ref _sh[195], _ln[195], ((V)(3D))))), Call(slab_16, V.Undef, ((V)((-6D))), ((V)(46D)), ((V)(15.2)), ((V)(28D)), ((V)(18D)), ((V)(0.6)), ((V)("#2c2d31")), Lit(ref _sh[196], _ln[196], ((V)(2D)), ((V)(0.9)))), Call(slab_16, V.Undef, ((V)((-6D))), ((V)(47D)), ((V)(15.6)), ((V)(24D)), ((V)(15D)), ((V)(0.2)), ((V)("#ffd66b")), Lit(ref _sh[197], _ln[197], ((V)(2D)), ((V)(0.18)), ((V)(1D)))), Call(slab_16, V.Undef, ((V)(14D)), ((V)(46D)), ((V)(15.2)), ((V)(9D)), ((V)(18D)), ((V)(0.6)), ((V)("#d5dde2")), Lit(ref _sh[198], _ln[198], ((V)(1D)))));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis1942, int _argc1935, V i_1941, V _a1938, V _a1939, V _a1940, V[] _rest1936) => {
MC[] _mc1943 = _mc;
return PushC(o_1923, ref _mc1943[164], Call(ball_15, V.Undef, ((V)(14D)), ((V)((58D - (ToNum(i_1941) * 3.4)))), ((V)(15.8)), ((V)(0.9)), ((V)((Truthy(i_1941) ? "#9aa1a6" : "#d9483b"))), Lit(ref _sh[199], _ln[199], ((V)(2D)), ((V)(6D)))));
}, 1, "", true));
InvokeC(o_1923, "push", ref _mc1944[165], Call(box_12, V.Undef, ((V)(4D)), ((V)(68D)), ((V)((-2D))), ((V)(22D)), ((V)(7D)), ((V)(14D)), ((V)("#f4f1ea")), Lit(ref _sh[200], _ln[200], ((V)(4D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(4D)), ((V)(68D)), ((V)(5.2)), ((V)(22D)), ((V)(6.6)), ((V)(0.3)), ((V)("#d9483b")), Lit(ref _sh[201], _ln[201], ((V)(2D)), ((V)(1D)))), Call(ball_15, V.Undef, ((V)((-2D))), ((V)(74.6)), ((V)((-1D))), ((V)(3D)), ((V)("#7a4a28")), Lit(ref _sh[202], _ln[202], ((V)(0.3)), ((V)(2D)), ((V)(8D)), ((V)(1D)))), Call(ball_15, V.Undef, ((V)(9D)), ((V)(74.6)), ((V)((-4D))), ((V)(2.2)), ((V)("#5a3a20")), Lit(ref _sh[203], _ln[203], ((V)(0.3)), ((V)(2D)), ((V)(8D)), ((V)(1D)))));
return o_1923;
return default;
}, 1, "build", true), Fn((V _arrowThis1952, int _argc1945, V c_1951, V _a1948, V _a1949, V _a1950, V[] _rest1946) => {
return Lit(ref _sh[204], _ln[204], Call(steam_51, V.Undef, c_1951, ((V)(4D)), ((V)(76D)), ((V)((-2D))), ((V)(0.8)), ((V)(3D)), ((V)("#9aa1a6"))));
}, 1, "fx", true));
}, 1, "", true), ref _ic528[61]);
SetC(N_24, "popper", Fn((V _arrowThis1960, int _argc1953, V S_1959, V _a1956, V _a1957, V _a1958, V[] _rest1954) => {
return Lit(ref _sh[215], _ln[215], ((V)(52D)), ((V)(64D)), Fn((V _arrowThis1968, int _argc1961, V P_1967, V _a1964, V _a1965, V _a1966, V[] _rest1962) => {
MC[] _mc1970 = _mc;
V o_1969 = default;
o_1969 = Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-6D))), ((V)(13D)), ((V)(16D)), ((V)("#d9363b")), Call(pt_38, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(20D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.88))))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(6.6)), ((V)(6D)), ((V)(3D)), ((V)(2D)), ((V)("#ffffff")), Lit(ref _sh[207], _ln[207], ((V)(1D)))));
InvokeC(o_1969, "push", ref _mc1970[166], Call(box_12, V.Undef, ((V)(0D)), ((V)(14D)), ((V)(7D)), ((V)(10D)), ((V)(4D)), ((V)(12D)), ((V)("#d9363b")), Call(pt_38, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(2D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(16D)), ((V)((-6D))), ((V)(11D)), ((V)(20D)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(20D)), ((V)(0.22)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(14D)), ((V)(0D)), ((V)(1D))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.55))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(36D)), ((V)((-6D))), ((V)(6D)), ((V)(4D)), ((V)("#f2c94c")), Call(pt_38, V.Undef, Lit(ref _sh[210], _ln[210], ((V)(14D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-6D))), ((V)(2D)), ((V)("#ffffff")), Lit(ref _sh[211], _ln[211], ((V)(3D)))));
Call(heap_60, V.Undef, o_1969, ((V)(0D)), ((V)(18D)), ((V)((-6D))), ((V)(9D)), ((V)(9D)), ((V)(3D)), ((V)(10D)), ((V)("ppd")), ((V)(0.8)));
InvokeC(o_1969, "push", ref _mc1970[167], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(20D)), ((V)(15D)), ((V)(9D)), ((V)("#ffffff")), Call(cer_36, V.Undef, Lit(ref _sh[212], _ln[212], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(20D)), ((V)(15.2)), ((V)(15.2)), ((V)(0.8)), ((V)(1.6)), ((V)(0D)), ((V)((2D * PI_31))), ((V)("#d9363b")), Call(pt_38, V.Undef, Lit(ref _sh[213], _ln[213], ((V)(22D))))));
Call(heap_60, V.Undef, o_1969, ((V)(0D)), ((V)(9D)), ((V)(20D)), ((V)(13.6)), ((V)(13.6)), ((V)(6D)), ((V)(22D)), ((V)("ppb")), ((V)(0.9)));
return o_1969;
return default;
}, 1, "build", true), Fn((V _arrowThis1978, int _argc1971, V c_1977, V _a1974, V _a1975, V _a1976, V[] _rest1972) => {
JsStrBuf f_1979 = null;
f_1979 = new JsStrBuf("");
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis1987, int _argc1980, V i_1986, V _a1983, V _a1984, V _a1985, V[] _rest1981) => {
MC[] _mc1994 = _mc;
IC[] _ic1995 = _ic;
V a_1988 = default;
V b_1989 = default;
V d_1990 = default;
double bg_1991 = 0;
V mx_1992 = default;
V my_1993 = default;
a_1988 = InvokeC(c_1977, "p", ref _mc1994[168], ((V)(0D)), ((V)(16D)), ((V)(13D)));
b_1989 = InvokeC(c_1977, "p", ref _mc1994[169], ((V)(((ToNum(i_1986) - 2.5) * 3D))), ((V)(10D)), ((V)((20D + ((ToNum(i_1986) % 3D) * 2D)))));
d_1990 = InvokeC(((V)((1.4 + ((ToNum(i_1986) % 3D) * 0.2)))), "toFixed", ref _mc1994[170], ((V)(1D)));
bg_1991 = (-ToNum(InvokeC(((V)((ToNum(i_1986) * 0.37))), "toFixed", ref _mc1994[171], ((V)(2D)))));
mx_1992 = Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(a_1988, 0), GetI(b_1989, 0))) / 2D))));
my_1993 = Call(f1_23, V.Undef, ((V)((Min(ToNum(GetI(a_1988, 1)), ToNum(GetI(b_1989, 1))) - (10D * ToNum(GetC(c_1977, "k", ref _ic1995[62])))))));
f_1979.S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(GetC(c_1977, "k", ref _ic1995[63]))))))).S("\" fill=\"#fff6dc\" stroke=\"#e8c870\" stroke-width=\"0.3\"><animateMotion dur=\"").V(d_1990).S("s\" begin=\"").N(bg_1991).S("s\" repeatCount=\"indefinite\" path=\"M").V(Call(P2_42, V.Undef, a_1988)).S("Q").V(mx_1992).S(" ").V(my_1993).S(" ").V(Call(P2_42, V.Undef, b_1989)).S("\"/>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;1;0")), d_1990, ((V)(bg_1991)))).S("</circle>");
return default;
}, 1, "", true));
return Lit(ref _sh[214], _ln[214], ((V)(f_1979.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic528[64]);
SetC(N_24, "popCart", Fn((V _arrowThis2003, int _argc1996, V S_2002, V _a1999, V _a2000, V _a2001, V[] _rest1997) => {
IC[] _ic2015 = _ic;
V royal_2004 = default;
V conc_2005 = default;
V fr_2006 = default;
V body_2007 = default;
double CX_2008 = 0;
double BH_2009 = 0;
double BY_2010 = 0;
double Y0_2011 = 0;
double W_2012 = 0;
double D_2013 = 0;
double H_2014 = 0;
royal_2004 = (!(!(Truthy(GetC(S_2002, "royal", ref _ic2015[65])))) ? V.True : V.False);
conc_2005 = (!(!(Truthy(GetC(S_2002, "conc", ref _ic2015[66])))) ? V.True : V.False);
fr_2006 = (Truthy(royal_2004) ? GOLD_27 : (Truthy(conc_2005) ? GOLD_27 : ((V)("#d5dde2"))));
body_2007 = ((V)((Truthy(royal_2004) ? "#7f2030" : (Truthy(conc_2005) ? "#f2efea" : "#d9363b"))));
CX_2008 = (Truthy(conc_2005) ? (-24D) : 0D);
BH_2009 = (Truthy(conc_2005) ? 46D : 40D);
BY_2010 = (Truthy(conc_2005) ? 0D : (Truthy(royal_2004) ? 10D : 7D));
Y0_2011 = (BY_2010 + BH_2009);
W_2012 = 46D;
D_2013 = 34D;
H_2014 = 42D;
return Lit(ref _sh[261], _ln[261], ((V)((Truthy(conc_2005) ? 116D : (Truthy(royal_2004) ? 84D : 64D)))), ((V)((Truthy(conc_2005) ? 50D : 46D))), Fn((V _arrowThis2022, int _argc2016, V _a2018, V _a2019, V _a2020, V _a2021, V[] _rest2017) => {
return Lit(ref _sh[216], _ln[216], ((V)((Y0_2011 + 26D))), ((V)(44D)), ((V)("url(#gWarm)")));
}, 0, "glow", true), Fn((V _arrowThis2030, int _argc2023, V P_2029, V _a2026, V _a2027, V _a2028, V[] _rest2024) => {
MC[] _mc2033 = _mc;
IC[] _ic2119 = _ic;
V o_2031 = default;
o_2031 = Arr();
if (Truthy(conc_2005)) {
V R_2032 = default;
InvokeC(o_2031, "push", ref _mc2033[172], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(112D)), ((V)(4D)), ((V)(46D)), ((V)("#1d1d20")), Lit(ref _sh[217], _ln[217], ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(110D)), ((V)((BH_2009 - 6D))), ((V)(44D)), body_2007, Call(cer_36, V.Undef, Lit(ref _sh[218], _ln[218], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((BH_2009 - 2D))), ((V)(0D)), ((V)(114D)), ((V)(2D)), ((V)(48D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[219], _ln[219], ((V)(2D))))));
InvokeC(Arr(((V)((-36D))), ((V)(0D)), ((V)(36D))), "forEach", ref _mc2033[174], Fn((V _arrowThis2041, int _argc2034, V x_2040, V _a2037, V _a2038, V _a2039, V[] _rest2035) => {
MC[] _mc2042 = _mc;
return InvokeC(o_2031, "push", ref _mc2042[173], Call(slab_16, V.Undef, x_2040, ((V)(9D)), ((V)(22.4)), ((V)(30D)), ((V)((BH_2009 - 18D))), ((V)(0.8)), Call(shade_21, V.Undef, body_2007, ((V)(0.95))), Call(cer_36, V.Undef, Lit(ref _sh[220], _ln[220], ((V)(2D))))), Call(box_12, V.Undef, x_2040, ((V)(10D)), ((V)(23D)), ((V)(30D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[221], _ln[221], ((V)(0D)), ((V)(1D))))));
}, 1, "", true));
R_2032 = Call(rng_50, V.Undef, ((V)("conc")));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2049, int _argc2043, V _a2045, V _a2046, V _a2047, V _a2048, V[] _rest2044) => {
MC[] _mc2050 = _mc;
return PushC(o_2031, ref _mc2050[175], Call(box_12, V.Undef, ((V)(((ToNum(Call(R_2032, V.Undef)) - 0.5) * 90D))), ((V)((6D + (ToNum(Call(R_2032, V.Undef)) * 30D)))), ((V)(22.2)), ((V)((20D + (ToNum(Call(R_2032, V.Undef)) * 20D)))), ((V)(0.5)), ((V)(0.2)), ((V)("#c9b98a")), Lit(ref _sh[222], _ln[222], ((V)(0D)), ((V)(1D)))));
}, 0, "", true));
} else {
if (Truthy(royal_2004)) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2033[179], Fn((V _arrowThis2058, int _argc2051, V sg_2057, V _a2054, V _a2055, V _a2056, V[] _rest2052) => {
MC[] _mc2060 = _mc;
double x_2059 = 0;
x_2059 = (ToNum(sg_2057) * 30D);
InvokeC(o_2031, "push", ref _mc2060[176], Call(solid_11, V.Undef, Lit(ref _sh[223], _ln[223], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(13D))), ((V)(13D)), ((V)(13D)), ((V)(18D)), Arr(Arr(((V)((x_2059 - 1.6))), ((V)(0D))), Arr(((V)((x_2059 + 1.6))), ((V)(0D)))), ((V)("#2c2420")), ((V)("wood")))), Call(solid_11, V.Undef, Lit(ref _sh[224], _ln[224], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(13D))), ((V)(11.4)), ((V)(11.4)), ((V)(18D)), Arr(Arr(((V)(((x_2059 + (ToNum(sg_2057) * 1.7)) - 0.1))), ((V)(0D))), Arr(((V)(((x_2059 + (ToNum(sg_2057) * 1.7)) + 0.1))), ((V)(0D)))), GOLD_27, ((V)("metal")))), Call(solid_11, V.Undef, Lit(ref _sh[225], _ln[225], ((V)("x")), ((V)("el")), Arr(((V)(0D)), ((V)(13D))), ((V)(2.4)), ((V)(2.4)), ((V)(10D)), Arr(Arr(((V)((x_2059 - 3D))), ((V)(0D))), Arr(((V)((x_2059 + 3D))), ((V)(0D)))), GOLD_27, ((V)("metal")))));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis2068, int _argc2061, V i_2067, V _a2064, V _a2065, V _a2066, V[] _rest2062) => {
MC[] _mc2079 = _mc;
double a_2069 = 0;
a_2069 = (((ToNum(i_2067) / 6D) * 2D) * PI_31);
InvokeC(Arr(((V)(4.4)), ((V)(7.4)), ((V)(10.2))), "forEach", ref _mc2079[178], Fn((V _arrowThis2077, int _argc2070, V rr_2076, V _a2073, V _a2074, V _a2075, V[] _rest2071) => {
MC[] _mc2078 = _mc;
return PushC(o_2031, ref _mc2078[177], Call(ball_15, V.Undef, ((V)((x_2059 + (ToNum(sg_2057) * 1.9)))), ((V)(((13D + (FdLibm.Sin(a_2069) * ToNum(rr_2076))) - 0.9))), ((V)((FdLibm.Cos(a_2069) * ToNum(rr_2076)))), ((V)(0.9)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[226], _ln[226], ((V)(2D)), ((V)(6D)), ((V)(1D))))));
}, 1, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
} else {
InvokeC(Arr(Arr(((V)((-22D))), ((V)((-14D)))), Arr(((V)(22D)), ((V)((-14D)))), Arr(((V)((-22D))), ((V)(14D))), Arr(((V)(22D)), ((V)(14D)))), "forEach", ref _mc2033[181], Fn((V _arrowThis2091, int _argc2080, V _a2082, V _a2083, V _a2084, V _a2085, V[] _rest2081) => {
MC[] _mc2092 = _mc;
V x_2088 = default;
V z_2090 = default;
{ V _t2086 = ListOf(_a2082);
{ V _t2087 = GetIdx(_t2086, 0D);
x_2088 = _t2087; }
{ V _t2089 = GetIdx(_t2086, 1D);
z_2090 = _t2089; }
}
return InvokeC(o_2031, "push", ref _mc2092[180], Call(solid_11, V.Undef, Lit(ref _sh[227], _ln[227], ((V)("x")), ((V)("el")), Arr(z_2090, ((V)(4D))), ((V)(4D)), ((V)(4D)), ((V)(12D)), Arr(Arr(((V)((ToNum(x_2088) - 1.5))), ((V)(0D))), Arr(Add(x_2088, ((V)(1.5))), ((V)(0D)))), ((V)("#1d1d20")))), Call(solid_11, V.Undef, Lit(ref _sh[228], _ln[228], ((V)("x")), ((V)("el")), Arr(z_2090, ((V)(4D))), ((V)(1.6)), ((V)(1.6)), ((V)(8D)), Arr(Arr(((V)((ToNum(x_2088) - 1.7))), ((V)(0D))), Arr(Add(x_2088, ((V)(1.7))), ((V)(0D)))), CH_28, ((V)("metal")))));
}, 1, "", true));
}
InvokeC(o_2031, "push", ref _mc2033[182], Call(box_12, V.Undef, ((V)(CX_2008)), ((V)(BY_2010)), ((V)(0D)), ((V)(52D)), ((V)(BH_2009)), ((V)(38D)), body_2007, Call(pt_38, V.Undef, Lit(ref _sh[229], _ln[229], ((V)(3D))))), Call(box_12, V.Undef, ((V)(CX_2008)), ((V)((Y0_2011 - 3D))), ((V)(0D)), ((V)(54D)), ((V)(3D)), ((V)(40D)), fr_2006, Call(mt_34, V.Undef, Lit(ref _sh[230], _ln[230], ((V)(2D))))), Call(slab_16, V.Undef, ((V)(CX_2008)), ((V)((BY_2010 + 5D))), ((V)(19.4)), ((V)(40D)), ((V)((BH_2009 - 13D))), ((V)(0.8)), Call(shade_21, V.Undef, body_2007, ((V)(1.08))), Call(pt_38, V.Undef, Lit(ref _sh[231], _ln[231], ((V)(2D))))), Call(box_12, V.Undef, ((V)(CX_2008)), ((V)((BY_2010 + 2D))), ((V)(19.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.6)), fr_2006, Call(mt_34, V.Undef, Lit(ref _sh[232], _ln[232], ((V)(0D)), ((V)(1D))))));
if (Truthy(royal_2004)) {
InvokeC(o_2031, "push", ref _mc2033[183], Call(slab_16, V.Undef, ((V)(CX_2008)), ((V)((BY_2010 + 9D))), ((V)(20.2)), ((V)(30D)), ((V)((BH_2009 - 21D))), ((V)(0.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[233], _ln[233], ((V)(6D)), ((V)(1D))))), Call(slab_16, V.Undef, ((V)(CX_2008)), ((V)((BY_2010 + 11D))), ((V)(20.5)), ((V)(26D)), ((V)((BH_2009 - 25D))), ((V)(0.4)), body_2007, Lit(ref _sh[234], _ln[234], ((V)(5D)), ((V)(1D)))));
InvokeC(Arr(Arr(((V)((-26D))), ((V)((-19D)))), Arr(((V)(26D)), ((V)((-19D)))), Arr(((V)((-26D))), ((V)(19D))), Arr(((V)(26D)), ((V)(19D)))), "forEach", ref _mc2033[185], Fn((V _arrowThis2104, int _argc2093, V _a2095, V _a2096, V _a2097, V _a2098, V[] _rest2094) => {
MC[] _mc2105 = _mc;
V x_2101 = default;
V z_2103 = default;
{ V _t2099 = ListOf(_a2095);
{ V _t2100 = GetIdx(_t2099, 0D);
x_2101 = _t2100; }
{ V _t2102 = GetIdx(_t2099, 1D);
z_2103 = _t2102; }
}
return PushC(o_2031, ref _mc2105[184], Call(ball_15, V.Undef, x_2101, ((V)((Y0_2011 - 2D))), z_2103, ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[235], _ln[235], ((V)(3D)), ((V)(8D))))));
}, 1, "", true));
}
}
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc2033[187], Fn((V _arrowThis2117, int _argc2106, V _a2108, V _a2109, V _a2110, V _a2111, V[] _rest2107) => {
MC[] _mc2118 = _mc;
V a_2114 = default;
V b_2116 = default;
{ V _t2112 = ListOf(_a2108);
{ V _t2113 = GetIdx(_t2112, 0D);
a_2114 = _t2113; }
{ V _t2115 = GetIdx(_t2112, 1D);
b_2116 = _t2115; }
}
return PushC(o_2031, ref _mc2118[186], Call(cyl_14, V.Undef, ((V)((CX_2008 + ((ToNum(a_2114) * W_2012) / 2D)))), ((V)(Y0_2011)), ((V)(((ToNum(b_2116) * D_2013) / 2D))), ((V)(1.4)), ((V)(H_2014)), fr_2006, Call(mt_34, V.Undef, Lit(ref _sh[236], _ln[236], ((V)(8D))))));
}, 1, "", true));
PushC(o_2031, ref _mc2033[188], Call(box_12, V.Undef, ((V)(CX_2008)), ((V)(Y0_2011)), ((V)(0D)), ((V)((W_2012 + 4D))), ((V)(1.6)), ((V)((D_2013 + 4D))), fr_2006, Call(mt_34, V.Undef, Lit(ref _sh[237], _ln[237], ((V)(1D))))));
Call(heap_60, V.Undef, o_2031, ((V)((CX_2008 + 1D))), ((V)((Y0_2011 + 7D))), ((V)(2D)), ((V)(18D)), ((V)(12D)), ((V)(7D)), ((V)(26D)), ((V)(JsStrBuf.Begin().S("pc").V(GetC(S_2002, "nm", ref _ic2119[67])).End())), ((V)(1D)));
InvokeC(o_2031, "push", ref _mc2033[189], Call(cyl_14, V.Undef, ((V)((CX_2008 - 4D))), ((V)((Y0_2011 + 34D))), ((V)((-4D))), ((V)(0.8)), ((V)(8D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[238], _ln[238], ((V)(4D))))), Call(cyl_14, V.Undef, ((V)((CX_2008 - 4D))), ((V)((Y0_2011 + 23D))), ((V)((-4D))), ((V)(8.6)), ((V)(9D)), (Truthy(royal_2004) ? GOLD_27 : ((V)("#c9d3d8"))), Call(mt_34, V.Undef, Lit(ref _sh[239], _ln[239], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)((CX_2008 - 4D))), ((V)((Y0_2011 + 32D))), ((V)((-4D))), ((V)(9D)), ((V)(1.2)), ((V)("#9aa3a8")), Call(mt_34, V.Undef, Lit(ref _sh[240], _ln[240], ((V)(16D))))));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2127, int _argc2120, V i_2126, V _a2123, V _a2124, V _a2125, V[] _rest2121) => {
return InvokeSpread(o_2031, "push", new ArrBuilder().Spread(Call(kern_59, V.Undef, ((V)(((CX_2008 - 4D) + ((ToNum(i_2126) - 2D) * 2.6)))), ((V)((Y0_2011 + 32.4))), ((V)(((-4D) + ((ToNum(i_2126) % 2D) * 2D)))), ((V)(0.85)), i_2126)).V);
}, 1, "", true));
PushC(o_2031, ref _mc2033[190], Call(ball_15, V.Undef, ((V)((CX_2008 + 12D))), ((V)((Y0_2011 + 36D))), ((V)(6D)), ((V)(2.6)), ((V)("#ffe9a0")), Call(em_25, V.Undef, Lit(ref _sh[241], _ln[241], ((V)(3D))))));
PushC(o_2031, ref _mc2033[191], Call(box_12, V.Undef, ((V)(CX_2008)), ((V)((Y0_2011 + 1.6))), ((V)(0D)), ((V)(W_2012)), ((V)((H_2014 - 1.6))), ((V)(D_2013)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[242], _ln[242], ((V)(1D)), ((V)(0.16))))));
InvokeC(o_2031, "push", ref _mc2033[192], Call(box_12, V.Undef, ((V)(CX_2008)), ((V)((Y0_2011 + H_2014))), ((V)(0D)), ((V)((W_2012 + 6D))), ((V)(3D)), ((V)((D_2013 + 6D))), fr_2006, Call(mt_34, V.Undef, Lit(ref _sh[243], _ln[243], ((V)(1D))))), Call(box_12, V.Undef, ((V)(CX_2008)), ((V)(((Y0_2011 + H_2014) + 3D))), ((V)(0D)), ((V)((W_2012 + 2D))), ((V)(4D)), ((V)((D_2013 + 2D))), body_2007, Call(pt_38, V.Undef, Lit(ref _sh[244], _ln[244], ((V)(2D))))), Call(slab_16, V.Undef, ((V)(CX_2008)), ((V)(((Y0_2011 + H_2014) + 7D))), ((V)(0D)), ((V)((W_2012 - 4D))), ((V)(13D)), ((V)(3D)), ((V)((Truthy(royal_2004) ? "#7f2030" : "#d9363b"))), Call(pt_38, V.Undef, Lit(ref _sh[245], _ln[245], ((V)(3D))))), Call(slab_16, V.Undef, ((V)(CX_2008)), ((V)(((Y0_2011 + H_2014) + 8.2))), ((V)(1.6)), ((V)((W_2012 - 7D))), ((V)(10.6)), ((V)(0.4)), (Truthy(royal_2004) ? GOLD_27 : ((V)("#ffffff"))), Lit(ref _sh[246], _ln[246], ((V)(2D)), ((V)(1D)))));
if (Truthy(royal_2004)) {
InvokeSpread(o_2031, "push", new ArrBuilder().Add(Call(ball_15, V.Undef, ((V)(CX_2008)), ((V)(((Y0_2011 + H_2014) + 22D))), ((V)(0D)), ((V)(3.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[247], _ln[247], ((V)(4D)))))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc2033[193], Fn((V _arrowThis2135, int _argc2128, V s_2134, V _a2131, V _a2132, V _a2133, V[] _rest2129) => {
return Call(ball_15, V.Undef, ((V)((CX_2008 + (ToNum(s_2134) * 20D)))), ((V)(((Y0_2011 + H_2014) + 20D))), ((V)(0D)), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[248], _ln[248], ((V)(3D)))));
}, 1, "", true))).V);
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2143, int _argc2136, V i_2142, V _a2139, V _a2140, V _a2141, V[] _rest2137) => {
MC[] _mc2144 = _mc;
return PushC(o_2031, ref _mc2144[194], Call(cyl_14, V.Undef, ((V)(((CX_2008 - 8D) + (ToNum(i_2142) * 4D)))), ((V)(((Y0_2011 + H_2014) + 19.6))), ((V)(0D)), ((V)(1D)), ((V)((4D + ((ToNum(i_2142) % 2D) * 2D)))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[249], _ln[249], ((V)(6D)), ((V)(0.9))))));
}, 1, "", true));
}
if (Truthy(conc_2005)) {
double nx_2145 = 0;
V R_2146 = default;
nx_2145 = 28D;
InvokeC(o_2031, "push", ref _mc2033[195], Call(box_12, V.Undef, ((V)(nx_2145)), ((V)(BH_2009)), ((V)(0D)), ((V)(34D)), ((V)(3D)), ((V)(26D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, Lit(ref _sh[250], _ln[250], ((V)(2D))))), Call(box_12, V.Undef, ((V)(nx_2145)), ((V)((BH_2009 + 3D))), ((V)(0D)), ((V)(32D)), ((V)(1D)), ((V)(24D)), ((V)("#3a3c48")), Call(mt_34, V.Undef, Lit(ref _sh[251], _ln[251], ((V)(1D))))));
R_2146 = Call(rng_50, V.Undef, ((V)("nacho")));
Call(rep_39, V.Undef, ((V)(16D)), Fn((V _arrowThis2154, int _argc2147, V i_2153, V _a2150, V _a2151, V _a2152, V[] _rest2148) => {
MC[] _mc2155 = _mc;
return PushC(o_2031, ref _mc2155[196], Call(solid_11, V.Undef, Lit(ref _sh[252], _ln[252], ((V)("y")), ((V)("poly")), Arr(((V)(((nx_2145 - 12D) + ((ToNum(i_2153) % 6D) * 4.8)))), ((V)((((-8D) + (System.Math.Floor((ToNum(i_2153) / 6D)) * 7D)) + (ToNum(Call(R_2146, V.Undef)) * 2D))))), Arr(Arr(((V)(0D)), ((V)(3.4))), Arr(((V)(3D)), ((V)((-2D)))), Arr(((V)((-3D))), ((V)((-2D))))), ((V)(((ToNum(Call(R_2146, V.Undef)) * PI_31) * 2D))), Arr(Arr(((V)(((BH_2009 + 4D) + ((ToNum(i_2153) % 3D) * 0.7)))), ((V)(0D))), Arr(((V)(((BH_2009 + 4.6) + ((ToNum(i_2153) % 3D) * 0.7)))), ((V)(0D)))), ((V)((NumTruthy((ToNum(i_2153) % 4D)) ? "#f2c14a" : "#e8a83a"))), ((V)("paint")))));
}, 1, "", true));
InvokeC(o_2031, "push", ref _mc2033[197], Call(cyl_14, V.Undef, ((V)((nx_2145 + 8D))), ((V)((BH_2009 + 4D))), ((V)(4D)), ((V)(4.4)), ((V)(2.6)), ((V)("#ffffff")), Call(cer_36, V.Undef, Lit(ref _sh[253], _ln[253], ((V)(14D))))), Call(cyl_14, V.Undef, ((V)((nx_2145 + 8D))), ((V)((BH_2009 + 6.2))), ((V)(4D)), ((V)(3.8)), ((V)(0.6)), ((V)("#f6b62c")), Lit(ref _sh[254], _ln[254], ((V)(12D)))));
Invoke(o_2031, "push", Call(cyl_14, V.Undef, ((V)((nx_2145 + 12D))), ((V)((BH_2009 + 4D))), ((V)((-8D))), ((V)(6D)), ((V)(16D)), ((V)("#f2d64a")), Call(pt_38, V.Undef, Lit(ref _sh[255], _ln[255], ((V)(14D))))), Call(cyl_14, V.Undef, ((V)((nx_2145 + 12D))), ((V)((BH_2009 + 20D))), ((V)((-8D))), ((V)(4D)), ((V)(3D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[256], _ln[256], ((V)(12D))))), Call(cyl_14, V.Undef, ((V)((nx_2145 + 12D))), ((V)((BH_2009 + 23D))), ((V)((-8D))), ((V)(1D)), ((V)(6D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[257], _ln[257], ((V)(6D))))), Call(box_12, V.Undef, ((V)((nx_2145 + 12D))), ((V)((BH_2009 + 28D))), ((V)((-4D))), ((V)(3D)), ((V)(2.4)), ((V)(9D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, Lit(ref _sh[258], _ln[258], ((V)(1D))))), Call(box_12, V.Undef, ((V)((nx_2145 + 12D))), ((V)((BH_2009 + 25D))), ((V)(1D)), ((V)(1.6)), ((V)(4D)), ((V)(1.6)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[259], _ln[259], ((V)(0.6))))));
}
return o_2031;
return default;
}, 1, "build", true), Fn((V _arrowThis2163, int _argc2156, V c_2162, V _a2159, V _a2160, V _a2161, V[] _rest2157) => {
MC[] _mc2167 = _mc;
IC[] _ic2168 = _ic;
V top_2164 = default;
JsStrBuf f_2165 = null;
V g_2166 = default;
top_2164 = InvokeC(c_2162, "p", ref _mc2167[198], ((V)((CX_2008 - 4D))), ((V)((Y0_2011 + 33.4))), ((V)((-4D))));
f_2165 = new JsStrBuf("");
f_2165.S("<g transform=\"").V(Call(plane_45, V.Undef, GetC(c_2162, "p", ref _ic2168[68]), ((V)(1.9)), ((V)(((Y0_2011 + H_2014) + 18.8))))).S(" translate(").N(CX_2008).S(" 0)\"><text x=\"0\" y=\"8.2\" text-anchor=\"middle\" font-family=\"Georgia, 'Times New Roman', serif\" font-weight=\"700\" font-size=\"7.4\" textLength=\"").N((W_2012 - 12D)).S("\" lengthAdjust=\"spacingAndGlyphs\" fill=\"").S((Truthy(royal_2004) ? "#7f2030" : "#d9363b")).S("\">POPCORN</text></g>");
Call(rep_39, V.Undef, ((V)(7D)), Fn((V _arrowThis2176, int _argc2169, V i_2175, V _a2172, V _a2173, V _a2174, V[] _rest2170) => {
MC[] _mc2181 = _mc;
IC[] _ic2182 = _ic;
V end_2177 = default;
V d_2178 = default;
double bg_2179 = 0;
Tup mid_2180 = default;
end_2177 = InvokeC(c_2162, "p", ref _mc2181[199], ((V)((CX_2008 + ((ToNum(i_2175) - 3D) * 4.4)))), ((V)((Y0_2011 + 12D))), ((V)((((ToNum(i_2175) % 3D) * 3D) - 1D))));
d_2178 = InvokeC(((V)((1.5 + ((ToNum(i_2175) % 3D) * 0.25)))), "toFixed", ref _mc2181[200], ((V)(2D)));
bg_2179 = (-ToNum(InvokeC(((V)((ToNum(i_2175) * 0.31))), "toFixed", ref _mc2181[201], ((V)(2D)))));
mid_2180 = new Tup(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(top_2164, 0), GetI(end_2177, 0))) / 2D)))), Call(f1_23, V.Undef, ((V)((ToNum(GetI(top_2164, 1)) - ((10D + ((ToNum(i_2175) % 2D) * 6D)) * ToNum(GetC(c_2162, "k", ref _ic2182[69]))))))));
f_2165.S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((1.5 * ToNum(GetC(c_2162, "k", ref _ic2182[70]))))))).S("\" fill=\"#fff6dc\" stroke=\"#e8c870\" stroke-width=\"0.3\"><animateMotion dur=\"").V(d_2178).S("s\" begin=\"").N(bg_2179).S("s\" repeatCount=\"indefinite\" keyPoints=\"0;1\" keyTimes=\"0;1\" path=\"M").V(Call(P2_42, V.Undef, top_2164)).S("Q").V(mid_2180.Get(0)).S(" ").V(mid_2180.Get(1)).S(" ").V(Call(P2_42, V.Undef, end_2177)).S("\"/>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;1;0")), d_2178, ((V)(bg_2179)), ((V)("0;0.1;0.85;1")))).S("</circle>");
return default;
}, 1, "", true));
g_2166 = InvokeC(c_2162, "p", ref _mc2167[202], ((V)(CX_2008)), ((V)((Y0_2011 + 24D))), ((V)(0D)));
f_2165.S("<ellipse cx=\"").V(GetI(InvokeC(Call(P2_42, V.Undef, g_2166), "split", ref _mc2167[203], ((V)(" "))), 0)).S("\" cy=\"").V(GetI(InvokeC(Call(P2_42, V.Undef, g_2166), "split", ref _mc2167[204], ((V)(" "))), 1)).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((22D * ToNum(GetC(c_2162, "k", ref _ic2168[71]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((18D * ToNum(GetC(c_2162, "k", ref _ic2168[72]))))))).S("\" fill=\"#ffd66b\" opacity=\"0.1\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.05;0.18;0.05")), ((V)(1.6)))).S("</ellipse>");
if (Truthy(royal_2004)) {
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2190, int _argc2183, V i_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
return ((V)(f_2165.V(Call(spark_52, V.Undef, c_2162, ((V)(((CX_2008 - 18D) + (ToNum(i_2189) * 18D)))), ((V)(((Y0_2011 + H_2014) + 18D))), ((V)(2D)), ((V)(0.7)), ((V)(((-ToNum(i_2189)) * 0.6))), ((V)("#fff1c4")))).Str));
}, 1, "", true));
}
if (Truthy(conc_2005)) {
f_2165.V(Call(steam_51, V.Undef, c_2162, ((V)(28D)), ((V)((BH_2009 + 6D))), ((V)(0D)), ((V)(0.7)), ((V)(3D))));
}
return Lit(ref _sh[260], _ln[260], ((V)(f_2165.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic528[73]);
SetC(N_24, "candyBar", Fn((V _arrowThis2198, int _argc2191, V S_2197, V _a2194, V _a2195, V _a2196, V[] _rest2192) => {
return Lit(ref _sh[274], _ln[274], ((V)(120D)), ((V)(48D)), Fn((V _arrowThis2205, int _argc2199, V _a2201, V _a2202, V _a2203, V _a2204, V[] _rest2200) => {
return Lit(ref _sh[262], _ln[262], ((V)(70D)), ((V)(60D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis2213, int _argc2206, V P_2212, V _a2209, V _a2210, V _a2211, V[] _rest2207) => {
MC[] _mc2240 = _mc;
V o_2214 = default;
V CC_2215 = default;
o_2214 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(116D)), ((V)(6D)), ((V)(42D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, Lit(ref _sh[263], _ln[263], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-4D))), ((V)(112D)), ((V)(44D)), ((V)(34D)), ((V)("#f1eee8")), Call(cer_36, V.Undef, Lit(ref _sh[264], _ln[264], ((V)(4D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(50D)), ((V)((-2D))), ((V)(116D)), ((V)(3D)), ((V)(40D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[265], _ln[265], ((V)(2D))))));
CC_2215 = Arr(Arr(((V)("#ff6ad5")), ((V)("#ffd66b"))), Arr(((V)("#6ac8ff")), ((V)("#ffffff"))), Arr(((V)("#a6f06a")), ((V)("#ff9d4a"))), Arr(((V)("#d9363b")), ((V)("#7a4a28"))));
InvokeC(CC_2215, "forEach", ref _mc2240[208], Fn((V _arrowThis2228, int _argc2216, V _a2218, V i_2222, V _a2220, V _a2221, V[] _rest2217) => {
MC[] _mc2230 = _mc;
double x_2229 = 0;
V a_2225 = default;
V b_2227 = default;
{ V _t2223 = ListOf(_a2218);
{ V _t2224 = GetIdx(_t2223, 0D);
a_2225 = _t2224; }
{ V _t2226 = GetIdx(_t2223, 1D);
b_2227 = _t2226; }
}
x_2229 = ((-42D) + (ToNum(i_2222) * 18D));
InvokeC(o_2214, "push", ref _mc2230[205], Call(cyl_14, V.Undef, ((V)(x_2229)), ((V)(53D)), ((V)((-8D))), ((V)(7D)), ((V)(4D)), ((V)("#3a3c48")), Call(mt_34, V.Undef, Lit(ref _sh[266], _ln[266], ((V)(14D))))), Call(cyl_14, V.Undef, ((V)(x_2229)), ((V)(57D)), ((V)((-8D))), ((V)(6.6)), ((V)(38D)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[267], _ln[267], ((V)(16D)), ((V)(0.25))))), Call(cyl_14, V.Undef, ((V)(x_2229)), ((V)(95D)), ((V)((-8D))), ((V)(7.2)), ((V)(3D)), ((V)("#3a3c48")), Call(mt_34, V.Undef, Lit(ref _sh[268], _ln[268], ((V)(14D))))));
Call(rep_39, V.Undef, ((V)(13D)), Fn((V _arrowThis2238, int _argc2231, V j_2237, V _a2234, V _a2235, V _a2236, V[] _rest2232) => {
MC[] _mc2239 = _mc;
return PushC(o_2214, ref _mc2239[206], Call(ball_15, V.Undef, ((V)((x_2229 + (((ToNum(j_2237) % 3D) - 1D) * 3.4)))), ((V)(((57.4 + (System.Math.Floor((ToNum(j_2237) / 3D)) * 5.2)) + (ToNum(j_2237) % 2D)))), ((V)(((-8D) + ((((ToNum(j_2237) * 7D) % 3D) - 1D) * 2.6)))), ((V)(2.2)), (NumTruthy((ToNum(j_2237) % 2D)) ? a_2225 : b_2227), Lit(ref _sh[269], _ln[269], ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
PushC(o_2214, ref _mc2230[207], Call(box_12, V.Undef, ((V)(x_2229)), ((V)(40D)), ((V)(13.6)), ((V)(7D)), ((V)(6D)), ((V)(3D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[270], _ln[270], ((V)(1D))))));
return default;
}, 2, "", true));
Call(bucket_71, V.Undef, o_2214, ((V)(36D)), ((V)(53D)), ((V)((-6D))), ((V)(10D)), ((V)(18D)), ((V)("cbb")));
Call(bucket_71, V.Undef, o_2214, ((V)(18D)), ((V)(53D)), ((V)(8D)), ((V)(7D)), ((V)(13D)), ((V)("cbs")));
InvokeC(o_2214, "push", ref _mc2240[209], Call(slab_16, V.Undef, ((V)(40D)), ((V)(18D)), ((V)(13.2)), ((V)(30D)), ((V)(20D)), ((V)(0.6)), ((V)("#1d2030")), Lit(ref _sh[271], _ln[271], ((V)(2D)))), Call(slab_16, V.Undef, ((V)(40D)), ((V)(19.5)), ((V)(13.6)), ((V)(26D)), ((V)(17D)), ((V)(0.2)), ((V)("#6ac8ff")), Call(em_25, V.Undef, Lit(ref _sh[272], _ln[272], ((V)(1.5)), ((V)(0.6))))));
return o_2214;
return default;
}, 1, "build", true), Fn((V _arrowThis2248, int _argc2241, V c_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
MC[] _mc2263 = _mc;
IC[] _ic2264 = _ic;
JsStrBuf f_2249 = null;
f_2249 = new JsStrBuf("");
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _mc2263[212], Fn((V _arrowThis2257, int _argc2250, V i_2256, V _a2253, V _a2254, V _a2255, V[] _rest2251) => {
MC[] _mc2261 = _mc;
IC[] _ic2262 = _ic;
double x_2258 = 0;
V a_2259 = default;
V b_2260 = default;
x_2258 = ((-42D) + (ToNum(i_2256) * 18D));
a_2259 = InvokeC(c_2247, "p", ref _mc2261[210], ((V)(x_2258)), ((V)(44D)), ((V)(14D)));
b_2260 = InvokeC(c_2247, "p", ref _mc2261[211], ((V)(x_2258)), ((V)(38D)), ((V)(16D)));
f_2249.S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(GetC(c_2247, "k", ref _ic2262[74]))))))).S("\" fill=\"").V(GetK(Arr(((V)("#ff6ad5")), ((V)("#6ac8ff")), ((V)("#a6f06a")), ((V)("#d9363b"))), i_2256)).S("\"><animateMotion dur=\"2.4s\" begin=\"").N(((-ToNum(i_2256)) * 0.6)).S("s\" repeatCount=\"indefinite\" path=\"M").V(Call(P2_42, V.Undef, a_2259)).S("L").V(Call(P2_42, V.Undef, b_2260)).S("\"/>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;1;0")), ((V)(2.4)), ((V)(((-ToNum(i_2256)) * 0.6))))).S("</circle>");
return default;
}, 1, "", true));
f_2249.S("<g transform=\"").V(Call(plane_45, V.Undef, GetC(c_2247, "p", ref _ic2264[75]), ((V)(14D)), ((V)(35D)))).S(" translate(40 0)\"><text x=\"0\" y=\"0\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"4\" fill=\"#ffffff\">PICK A TREAT").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("1;0.4;1")), ((V)(1.6)))).S("</text></g>");
return Lit(ref _sh[273], _ln[273], ((V)(f_2249.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic528[76]);
holoFig_72 = Fn((V _arrowThis2277, int _argc2265, V c_2271, V x_2272, V y_2273, V z_2274, V[] _rest2266) => {
MC[] _mc2282 = _mc;
IC[] _ic2283 = _ic;
V q_2278 = default;
double u_2279 = 0;
V body_2280 = default;
V scan_2281 = default;
V s_2275 = default;
V dur_2276 = default;
s_2275 = (_argc2265 > 4 ? _rest2266[0] : V.Undef);
dur_2276 = (_argc2265 > 5 ? _rest2266[1] : V.Undef);
q_2278 = InvokeC(c_2271, "p", ref _mc2282[213], x_2272, y_2273, z_2274);
u_2279 = (ToNum(GetC(c_2271, "k", ref _ic2283[77])) * ToNum(s_2275));
body_2280 = ((V)(JsStrBuf.Begin().S("<ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((13D * u_2279))))).S("\" fill=\"url(#hgB)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.7 * u_2279))))).S("\"/>").V(InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc2282[214], Fn((V _arrowThis2291, int _argc2284, V sg_2290, V _a2287, V _a2288, V _a2289, V[] _rest2285) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2290) * 9D) * u_2279))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-13D) * u_2279))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * u_2279))))).S("\" fill=\"url(#hgB)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.6 * u_2279))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc2282[215], ((V)("")))).S("<ellipse cx=\"0\" cy=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2279))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((8D * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6D * u_2279))))).S("\" fill=\"#e8fdff\" opacity=\"0.35\"/>").V(InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc2282[216], Fn((V _arrowThis2299, int _argc2292, V sg_2298, V _a2295, V _a2296, V _a2297, V[] _rest2293) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2298) * 5D) * u_2279))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-3D) * u_2279))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * u_2279))))).S("\" fill=\"#0a3a52\"/>").End()));
}, 1, "", true)), "join", ref _mc2282[217], ((V)("")))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-3D) * u_2279))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * u_2279))))).S("Q0 ").V(Call(f1_23, V.Undef, ((V)((5D * u_2279))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * u_2279))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * u_2279))))).S("\" fill=\"none\" stroke=\"#0a3a52\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * u_2279))))).S("\" stroke-linecap=\"round\"/>").V(InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc2282[218], Fn((V _arrowThis2307, int _argc2300, V sg_2306, V _a2303, V _a2304, V _a2305, V[] _rest2301) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2306) * 14D) * u_2279))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * u_2279))))).S(")\"><g>").V(Call(at_41, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N((ToNum(sg_2306) * 10D)).S(";").N((ToNum(sg_2306) * (-40D))).S(";").N((ToNum(sg_2306) * 10D)).End())), ((V)(0.8)), ((V)((GtN(sg_2306, 0D) ? (-0.4) : 0D))))).S("<ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((ToNum(sg_2306) * 3D) * u_2279))))).S("\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * u_2279))))).S("\" fill=\"url(#hgB)\" stroke=\"#d8fbff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * u_2279))))).S("\"/></g></g>").End()));
}, 1, "", true)), "join", ref _mc2282[219], ((V)("")))).End()));
scan_2281 = ((V)(JsStrBuf.Begin().S("<g clip-path=\"url(#hgC)\" opacity=\"0.5\"><g>").V(Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(f1_23, V.Undef, ((V)(((-14D) * u_2279))))).S(";0 ").V(Call(f1_23, V.Undef, ((V)((14D * u_2279))))).End())), ((V)(1.6)))).V(InvokeC(Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis2315, int _argc2308, V i_2314, V _a2311, V _a2312, V _a2313, V[] _rest2309) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-20D) * u_2279))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((((-28D) + (ToNum(i_2314) * 7D)) * u_2279))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((40D * u_2279))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * u_2279))))).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc2282[220], ((V)("")))).S("</g></g>").End()));
return Lit(ref _sh[275], _ln[275], ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hgB\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#e8fdff\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#4fc8f0\" stop-opacity=\"0.35\"/></radialGradient><clipPath id=\"hgC\"><ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((15D * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((13D * u_2279))))).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)(((-9D) * u_2279))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-13D) * u_2279))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * u_2279))))).S("\"/><ellipse cx=\"").V(Call(f1_23, V.Undef, ((V)((9D * u_2279))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-13D) * u_2279))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((4D * u_2279))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((6.5 * u_2279))))).S("\"/></clipPath>").End())), ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_42, V.Undef, q_2278)).S(")\"><g>").V(Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)(((-5D) * u_2279))))).S(";0 0").End())), ((V)(1.6)))).S("<g>").V(Call(at_41, V.Undef, ((V)("scale")), ((V)("1 1;0.12 1;-1 1;0.12 1;1 1")), (dur_2276 is var _t2316 && Truthy(_t2316) ? _t2316 : ((V)(6D))))).S("<g>").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.9;0.9;0.4;0.9;0.9;0.6;0.9")), ((V)(3.2)), ((V)(0D)), ((V)("0;0.42;0.45;0.48;0.8;0.82;1")))).V(body_2280).V(scan_2281).S("</g></g></g></g>").End())));
return default;
}, 6, "", true);
ringH_73 = Fn((V _arrowThis2332, int _argc2317, V c_2323, V y_2324, V cz_2325, V r_2326, V[] _rest2318) => {
IC[] _ic2333 = _ic;
V col_2327 = default;
V w_2328 = default;
V dash_2329 = default;
V d_2330 = default;
V rev_2331 = default;
col_2327 = (_argc2317 > 4 ? _rest2318[0] : V.Undef);
w_2328 = (_argc2317 > 5 ? _rest2318[1] : V.Undef);
dash_2329 = (_argc2317 > 6 ? _rest2318[2] : V.Undef);
d_2330 = (_argc2317 > 7 ? _rest2318[3] : V.Undef);
rev_2331 = (_argc2317 > 8 ? _rest2318[4] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_2323, "p", ref _ic2333[78]), y_2324)).S(" translate(0 ").V(cz_2325).S(")\"><ellipse rx=\"").V(r_2326).S("\" ry=\"").V(r_2326).S("\" fill=\"none\" stroke=\"").V(col_2327).S("\" stroke-width=\"").V(w_2328).S("\" stroke-dasharray=\"").V(dash_2329).S("\" filter=\"url(#gw2)\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;").S((Truthy(rev_2331) ? "" : "-")).V(Call(f1_23, V.Undef, ((V)(((2D * PI_31) * ToNum(r_2326)))))).End())), d_2330)).S("</ellipse></g>").End()));
}, 9, "", true);
holo0_74 = GetC(N_24, "holo", ref _ic528[79]);
SetC(N_24, "holo", Fn((V _arrowThis2341, int _argc2334, V S_2340, V _a2337, V _a2338, V _a2339, V[] _rest2335) => {
IC[] _ic2344 = _ic;
V D_2342 = default;
V f0_2343 = default;
D_2342 = Call(holo0_74, V.Undef, S_2340);
f0_2343 = GetC(D_2342, "fx", ref _ic2344[80]);
SetC(D_2342, "fx", Fn((V _arrowThis2352, int _argc2345, V c_2351, V _a2348, V _a2349, V _a2350, V[] _rest2346) => {
MC[] _mc2359 = _mc;
IC[] _ic2360 = _ic;
V F_2353 = default;
JsStrBuf f_2354 = null;
V a_2355 = default;
V b_2356 = default;
V defs_2357 = default;
F_2353 = (Truthy(f0_2343) ? (Call(f0_2343, V.Undef, c_2351) is var _t2358 && Truthy(_t2358) ? _t2358 : NewObj(0).V) : NewObj(0).V);
f_2354 = new JsStrBuf("");
f_2354.V(Add(Add(Call(ringH_73, V.Undef, c_2351, ((V)(30D)), ((V)(0D)), ((V)(26D)), ((V)("#c9f4ff")), ((V)(0.9)), ((V)("6 4")), ((V)(4D))), Call(ringH_73, V.Undef, c_2351, ((V)(60D)), ((V)(0D)), ((V)(30D)), ((V)("#8fe8ff")), ((V)(0.9)), ((V)("3 5")), ((V)(3D)), ((V)(1D)))), Call(ringH_73, V.Undef, c_2351, ((V)(84D)), ((V)(0D)), ((V)(31D)), ((V)("#e8fdff")), ((V)(0.6)), ((V)("10 8")), ((V)(5D)))));
a_2355 = InvokeC(c_2351, "p", ref _mc2359[221], ((V)(0D)), ((V)(8D)), ((V)(0D)));
b_2356 = InvokeC(c_2351, "p", ref _mc2359[222], ((V)(0D)), ((V)(86D)), ((V)(0D)));
f_2354.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, a_2355)).S(")\"><ellipse cx=\"0\" cy=\"0\" rx=\"").V(Call(f1_23, V.Undef, ((V)((24D * ToNum(GetC(c_2351, "k", ref _ic2360[81]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((24D * ToNum(GetC(c_2351, "k", ref _ic2360[82]))) * ToNum(GetC(X_9, "SA", ref _ic2360[83]))))))).S("\" fill=\"#c9f4ff\" opacity=\"0.5\">").V(Call(at_41, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(b_2356, 1)) - ToNum(GetI(a_2355, 1))))))).End())), ((V)(2.4)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.6;0.6;0")), ((V)(2.4)))).V(Call(an_40, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((24D * ToNum(GetC(c_2351, "k", ref _ic2360[84]))))))).S(";").V(Call(f1_23, V.Undef, ((V)((32D * ToNum(GetC(c_2351, "k", ref _ic2360[85]))))))).End())), ((V)(2.4)))).S("</ellipse></g>");
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis2368, int _argc2361, V i_2367, V _a2364, V _a2365, V _a2366, V[] _rest2362) => {
return ((V)(f_2354.V(Call(spark_52, V.Undef, c_2351, ((V)((((ToNum(i_2367) % 3D) - 1D) * 18D))), ((V)((20D + (ToNum(i_2367) * 11D)))), ((V)(((NumTruthy((ToNum(i_2367) % 2D)) ? 1D : (-1D)) * 8D))), ((V)(0.6)), ((V)(((-ToNum(i_2367)) * 0.5))), ((V)("#e8fdff")), ((V)(2.4)))).Str));
}, 1, "", true));
defs_2357 = Add((GetC(F_2353, "defs", ref _ic2360[86]) is var _t2369 && Truthy(_t2369) ? _t2369 : ((V)(""))), GLOW_48);
if (Truthy(InvokeC(NewRegExp(RX11, "mascot|dancer|idol|stage", ""), "test", ref _mc2359[223], GetC(S_2340, "nm", ref _ic2360[87])))) {
V H_2370 = default;
H_2370 = Call(holoFig_72, V.Undef, c_2351, ((V)(0D)), ((V)(48D)), ((V)(0D)), ((V)(1.15)), ((V)(5D)));
defs_2357 = Add(defs_2357, GetC(H_2370, "defs", ref _ic2360[88]));
f_2354.V(GetC(H_2370, "svg", ref _ic2360[89]));
}
return Object_assign(NewObj(0).V, F_2353, Lit(ref _sh[276], _ln[276], defs_2357, ((V)(JsStrBuf.Begin().V((GetC(F_2353, "front", ref _ic2360[90]) is var _t2371 && Truthy(_t2371) ? _t2371 : ((V)("")))).S(f_2354.Str).End()))));
return default;
}, 1, "", true), ref _ic2344[91]);
return D_2342;
return default;
}, 1, "", true), ref _ic528[92]);
SetC(N_24, "holoStage", Fn((V _arrowThis2379, int _argc2372, V S_2378, V _a2375, V _a2376, V _a2377, V[] _rest2373) => {
return Lit(ref _sh[288], _ln[288], ((V)(160D)), ((V)(120D)), Fn((V _arrowThis2386, int _argc2380, V _a2382, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
return Lit(ref _sh[277], _ln[277], ((V)(60D)), ((V)(92D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis2394, int _argc2387, V P_2393, V _a2390, V _a2391, V _a2392, V[] _rest2388) => {
MC[] _mc2396 = _mc;
V o_2395 = default;
o_2395 = Arr();
PushC(o_2395, ref _mc2396[224], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(4D)), ((V)(76D)), ((V)(58D)), ((V)(10D)), ((V)(4D)), ((V)((PI_31 * 1.02))), ((V)((PI_31 * 1.98))), ((V)("#23252e")), Call(mt_34, V.Undef, Lit(ref _sh[278], _ln[278], ((V)(20D))))));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis2404, int _argc2397, V i_2403, V _a2400, V _a2401, V _a2402, V[] _rest2398) => {
MC[] _mc2409 = _mc;
double t_2405 = 0;
double x_2406 = 0;
double z_2407 = 0;
double h_2408 = 0;
t_2405 = (PI_31 * (1.06 + ((0.88 * ToNum(i_2403)) / 10D)));
x_2406 = (FdLibm.Cos(t_2405) * 70D);
z_2407 = (4D + (FdLibm.Sin(t_2405) * 53D));
h_2408 = ((52D + (62D * Pow(FdLibm.Sin(((PI_31 * ToNum(Add(i_2403, ((V)(0.5))))) / 11D)), 1.4))) + ((ToNum(i_2403) % 2D) * 8D));
InvokeC(o_2395, "push", ref _mc2409[225], Call(box_12, V.Undef, ((V)(x_2406)), ((V)(4D)), ((V)(z_2407)), ((V)(16D)), ((V)(h_2408)), ((V)(3.2)), ((V)((NumTruthy((ToNum(i_2403) % 2D)) ? "#6b4226" : "#7d5232"))), Call(wd_35, V.Undef, Lit(ref _sh[279], _ln[279], ((V)(t_2405)), ((V)(1.4))))), Call(box_12, V.Undef, ((V)(x_2406)), ((V)((4D + h_2408))), ((V)(z_2407)), ((V)(16.4)), ((V)(1.4)), ((V)(3.6)), ((V)("#8fe8ff")), Call(em_25, V.Undef, Lit(ref _sh[280], _ln[280], ((V)(t_2405)), ((V)(0.6))))));
return default;
}, 1, "", true));
Invoke(o_2395, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(48D)), ((V)(6D)), ((V)("#1d1f28")), Call(mt_34, V.Undef, Lit(ref _sh[281], _ln[281], ((V)(30D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(14D)), ((V)(47D)), ((V)(1.2)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[282], _ln[282], ((V)(30D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(7.2)), ((V)(14D)), ((V)(44D)), ((V)(4D)), ((V)("#2a2d3a")), Call(mt_34, V.Undef, Lit(ref _sh[283], _ln[283], ((V)(30D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(11.2)), ((V)(14D)), ((V)(36D)), ((V)(0.8)), ((V)("#8fe8ff")), Call(em_25, V.Undef, Lit(ref _sh[284], _ln[284], ((V)(30D)), ((V)(0.9))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(11.2)), ((V)(14D)), ((V)(22D)), ((V)(1.4)), ((V)("#c9f4ff")), Call(em_25, V.Undef, Lit(ref _sh[285], _ln[285], ((V)(24D))))));
Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis2417, int _argc2410, V i_2416, V _a2413, V _a2414, V _a2415, V[] _rest2411) => {
MC[] _mc2419 = _mc;
double a_2418 = 0;
a_2418 = (((ToNum(i_2416) / 12D) * 2D) * PI_31);
PushC(o_2395, ref _mc2419[226], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_2418) * 41D))), ((V)(11.2)), ((V)((14D + (FdLibm.Sin(a_2418) * 41D)))), ((V)(1.3)), ((V)("#8fe8ff")), Call(em_25, V.Undef, Lit(ref _sh[286], _ln[286], ((V)(2D)), ((V)(6D))))));
return default;
}, 1, "", true));
return o_2395;
return default;
}, 1, "build", true), Fn((V _arrowThis2427, int _argc2420, V c_2426, V _a2423, V _a2424, V _a2425, V[] _rest2421) => {
MC[] _mc2434 = _mc;
IC[] _ic2435 = _ic;
V e_2428 = default;
V tp_2429 = default;
V u_2430 = default;
JsStrBuf f_2431 = null;
JsStrBuf under_2432 = null;
V H_2433 = default;
e_2428 = InvokeC(c_2426, "p", ref _mc2434[227], ((V)(0D)), ((V)(12D)), ((V)(14D)));
tp_2429 = InvokeC(c_2426, "p", ref _mc2434[228], ((V)(0D)), ((V)(104D)), ((V)(14D)));
u_2430 = GetC(c_2426, "k", ref _ic2435[93]);
f_2431 = new JsStrBuf("");
under_2432 = new JsStrBuf("");
f_2431.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(e_2428, 0)) - (30D * ToNum(u_2430))))))).S(" ").V(Call(f1_23, V.Undef, GetI(e_2428, 1))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(tp_2429, 0)) - (40D * ToNum(u_2430))))))).S(" ").V(Call(f1_23, V.Undef, GetI(tp_2429, 1))).S("L").V(Call(f1_23, V.Undef, Add(GetI(tp_2429, 0), ((V)((40D * ToNum(u_2430))))))).S(" ").V(Call(f1_23, V.Undef, GetI(tp_2429, 1))).S("L").V(Call(f1_23, V.Undef, Add(GetI(e_2428, 0), ((V)((30D * ToNum(u_2430))))))).S(" ").V(Call(f1_23, V.Undef, GetI(e_2428, 1))).S("Z\" fill=\"url(#hgCone)\" opacity=\"0.7\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.55;0.85;0.6;0.8;0.55")), ((V)(2.2)))).S("</path>");
f_2431.V(Add(Add(Call(ringH_73, V.Undef, c_2426, ((V)(22D)), ((V)(14D)), ((V)(30D)), ((V)("#c9f4ff")), ((V)(1D)), ((V)("8 5")), ((V)(4D))), Call(ringH_73, V.Undef, c_2426, ((V)(58D)), ((V)(14D)), ((V)(34D)), ((V)("#8fe8ff")), ((V)(1D)), ((V)("4 6")), ((V)(3D)), ((V)(1D)))), Call(ringH_73, V.Undef, c_2426, ((V)(94D)), ((V)(14D)), ((V)(38D)), ((V)("#e8fdff")), ((V)(0.7)), ((V)("14 9")), ((V)(6D)))));
H_2433 = Call(holoFig_72, V.Undef, c_2426, ((V)(0D)), ((V)(60D)), ((V)(14D)), ((V)(2.1)), ((V)(6D)));
f_2431.V(GetC(H_2433, "svg", ref _ic2435[94]));
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis2443, int _argc2436, V i_2442, V _a2439, V _a2440, V _a2441, V[] _rest2437) => {
MC[] _mc2449 = _mc;
double x_2444 = 0;
double z_2445 = 0;
V a_2446 = default;
V b_2447 = default;
V d_2448 = default;
x_2444 = (((ToNum(i_2442) % 5D) - 2D) * 12D);
z_2445 = (14D + (NumTruthy((ToNum(i_2442) % 2D)) ? 10D : (-10D)));
a_2446 = InvokeC(c_2426, "p", ref _mc2449[229], ((V)(x_2444)), ((V)(14D)), ((V)(z_2445)));
b_2447 = InvokeC(c_2426, "p", ref _mc2449[230], ((V)(x_2444)), ((V)(96D)), ((V)(z_2445)));
d_2448 = InvokeC(((V)((2.6 + ((ToNum(i_2442) % 3D) * 0.5)))), "toFixed", ref _mc2449[231], ((V)(1D)));
f_2431.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(a_2446, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(a_2446, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(u_2430)))))).S("\" fill=\"#e8fdff\">").V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_2446, 1))).S(";").V(Call(f1_23, V.Undef, GetI(b_2447, 1))).End())), d_2448, ((V)(((-ToNum(i_2442)) * 0.41))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_2448, ((V)(((-ToNum(i_2442)) * 0.41))))).S("</circle>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(11D)), Fn((V _arrowThis2457, int _argc2450, V i_2456, V _a2453, V _a2454, V _a2455, V[] _rest2451) => {
MC[] _mc2464 = _mc;
double t_2458 = 0;
double h_2459 = 0;
double x_2460 = 0;
double z_2461 = 0;
V a_2462 = default;
V b_2463 = default;
t_2458 = (PI_31 * (1.06 + ((0.88 * ToNum(i_2456)) / 10D)));
h_2459 = ((52D + (62D * Pow(FdLibm.Sin(((PI_31 * ToNum(Add(i_2456, ((V)(0.5))))) / 11D)), 1.4))) + ((ToNum(i_2456) % 2D) * 8D));
x_2460 = (FdLibm.Cos(t_2458) * 70D);
z_2461 = (4D + (FdLibm.Sin(t_2458) * 53D));
a_2462 = InvokeC(c_2426, "p", ref _mc2464[232], ((V)((x_2460 - (FdLibm.Cos(t_2458) * 8D)))), ((V)(((4D + h_2459) + 1.4))), ((V)((z_2461 - (FdLibm.Sin(t_2458) * 8D)))));
b_2463 = InvokeC(c_2426, "p", ref _mc2464[233], ((V)((x_2460 + (FdLibm.Cos(t_2458) * 8D)))), ((V)(((4D + h_2459) + 1.4))), ((V)((z_2461 + (FdLibm.Sin(t_2458) * 8D)))));
f_2431.S("<path d=\"M").V(Call(P2_42, V.Undef, a_2462)).S("L").V(Call(P2_42, V.Undef, b_2463)).S("\" stroke=\"#e8fdff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_2430)))))).S("\" stroke-linecap=\"round\" filter=\"url(#gw2)\" opacity=\"0.2\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.15;1;0.15")), ((V)(1.2)), ((V)(((-System.Math.Abs((ToNum(i_2456) - 5D))) * 0.12))))).V(Call(an_40, V.Undef, ((V)("stroke")), ((V)("#e8fdff;#8fe8ff;#b48cff;#e8fdff")), ((V)(4.8)))).S("</path>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2472, int _argc2465, V i_2471, V _a2468, V _a2469, V _a2470, V[] _rest2466) => {
IC[] _ic2473 = _ic;
return ((V)(under_2432.S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_2426, "p", ref _ic2473[95]), ((V)(0.4)))).S(" translate(0 14)\"><ellipse rx=\"50\" ry=\"50\" fill=\"none\" stroke=\"#8fe8ff\" stroke-width=\"1.4\">").V(Call(an_40, V.Undef, ((V)("rx")), ((V)("48;92")), ((V)(3D)), ((V)((-ToNum(i_2471)))))).V(Call(an_40, V.Undef, ((V)("ry")), ((V)("48;92")), ((V)(3D)), ((V)((-ToNum(i_2471)))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.7;0")), ((V)(3D)), ((V)((-ToNum(i_2471)))))).S("</ellipse></g>").Str));
}, 1, "", true));
return Lit(ref _sh[287], _ln[287], ((V)(JsStrBuf.Begin().V(Add(GLOW_48, GetC(H_2433, "defs", ref _ic2435[96]))).S("<linearGradient id=\"hgCone\" x1=\"0\" y1=\"1\" x2=\"0\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8fe8ff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#8fe8ff\" stop-opacity=\"0\"/></linearGradient>").End())), ((V)(under_2432.Str)), ((V)(f_2431.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic528[97]);
VEL_75 = ((V)("#7f2030"));
VELD_76 = ((V)("#5e1622"));
IVORY_77 = ((V)("#f6efe0"));
MARB_78 = ((V)("#f2efea"));
veins_79 = Fn((V _arrowThis2489, int _argc2474, V o_2480, V R_2481, V x_2482, V y_2483, V[] _rest2475) => {
V z_2484 = default;
V w_2485 = default;
V d_2486 = default;
V n_2487 = default;
V col_2488 = default;
z_2484 = (_argc2474 > 4 ? _rest2475[0] : V.Undef);
w_2485 = (_argc2474 > 5 ? _rest2475[1] : V.Undef);
d_2486 = (_argc2474 > 6 ? _rest2475[2] : V.Undef);
n_2487 = (_argc2474 > 7 ? _rest2475[3] : V.Undef);
col_2488 = (_argc2474 > 8 ? _rest2475[4] : V.Undef);
return Call(rep_39, V.Undef, n_2487, Fn((V _arrowThis2496, int _argc2490, V _a2492, V _a2493, V _a2494, V _a2495, V[] _rest2491) => {
MC[] _mc2498 = _mc;
return PushC(o_2480, ref _mc2498[234], Call(box_12, V.Undef, Add(x_2482, ((V)((((ToNum(Call(R_2481, V.Undef)) - 0.5) * ToNum(w_2485)) * 0.8)))), y_2483, Add(z_2484, ((V)((((ToNum(Call(R_2481, V.Undef)) - 0.5) * ToNum(d_2486)) * 0.7)))), ((V)((18D + (ToNum(Call(R_2481, V.Undef)) * 26D)))), ((V)(0.15)), ((V)(0.8)), (col_2488 is var _t2497 && Truthy(_t2497) ? _t2497 : ((V)("#c9b98a"))), Lit(ref _sh[289], _ln[289], ((V)(((ToNum(Call(R_2481, V.Undef)) - 0.5) * 1.6))), ((V)(0D)), ((V)(1D)))));
}, 0, "", true));
}, 9, "", true);
goldPost_80 = Fn((V _arrowThis2511, int _argc2499, V o_2505, V x_2506, V z_2507, V y_2508, V[] _rest2500) => {
MC[] _mc2512 = _mc;
V h_2509 = default;
V r_2510 = default;
h_2509 = (_argc2499 > 4 ? _rest2500[0] : V.Undef);
r_2510 = (_argc2499 > 5 ? _rest2500[1] : V.Undef);
return InvokeC(o_2505, "push", ref _mc2512[235], Call(cyl_14, V.Undef, x_2506, y_2508, z_2507, r_2510, h_2509, GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[290], _ln[290], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.5))), Arr(((V)((ToNum(h_2509) * 0.06))), ((V)(0D)), ((V)(1.1))), Arr(((V)((ToNum(h_2509) * 0.12))), ((V)(0D)), ((V)(1.5))), Arr(((V)((ToNum(h_2509) * 0.16))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(h_2509) * 0.84))), ((V)(0D)), ((V)(0.9))), Arr(((V)((ToNum(h_2509) * 0.9))), ((V)(0D)), ((V)(1.4))), Arr(h_2509, ((V)(0D)), ((V)(1D))))))), Call(ball_15, V.Undef, x_2506, Add(y_2508, h_2509), z_2507, ((V)((ToNum(r_2510) * 1.5))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[291], _ln[291], ((V)(4D)), ((V)(10D))))));
}, 6, "", true);
tuftGrid_81 = Fn((V _arrowThis2529, int _argc2513, V o_2519, V x0_2520, V x1_2521, V y0_2522, V[] _rest2514) => {
V y1_2523 = default;
V z_2524 = default;
V cols_2525 = default;
V rows_2526 = default;
V col_2527 = default;
V btn_2528 = default;
y1_2523 = (_argc2513 > 4 ? _rest2514[0] : V.Undef);
z_2524 = (_argc2513 > 5 ? _rest2514[1] : V.Undef);
cols_2525 = (_argc2513 > 6 ? _rest2514[2] : V.Undef);
rows_2526 = (_argc2513 > 7 ? _rest2514[3] : V.Undef);
col_2527 = (_argc2513 > 8 ? _rest2514[4] : V.Undef);
btn_2528 = (_argc2513 > 9 ? _rest2514[5] : V.Undef);
return Call(rep_39, V.Undef, rows_2526, Fn((V _arrowThis2537, int _argc2530, V j_2536, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
return Call(rep_39, V.Undef, ((V)((ToNum(cols_2525) - (ToNum(j_2536) % 2D)))), Fn((V _arrowThis2545, int _argc2538, V i_2544, V _a2541, V _a2542, V _a2543, V[] _rest2539) => {
MC[] _mc2548 = _mc;
V x_2546 = default;
V y_2547 = default;
x_2546 = Add(x0_2520, ((V)((((ToNum(x1_2521) - ToNum(x0_2520)) * ToNum(Add(i_2544, ((V)((NumTruthy((ToNum(j_2536) % 2D)) ? 1D : 0.5)))))) / ToNum(cols_2525)))));
y_2547 = Add(y0_2522, ((V)((((ToNum(y1_2523) - ToNum(y0_2522)) * ToNum(Add(j_2536, ((V)(0.5))))) / ToNum(rows_2526)))));
InvokeC(o_2519, "push", ref _mc2548[236], Call(ball_15, V.Undef, x_2546, y_2547, z_2524, ((V)(3D)), Call(shade_21, V.Undef, col_2527, ((V)(0.78))), Lit(ref _sh[292], _ln[292], ((V)(0.22)), ((V)(3D)), ((V)(8D)), ((V)(1D)), ((V)(0D)))), Call(ball_15, V.Undef, x_2546, y_2547, Add(z_2524, ((V)(0.6))), ((V)(1.4)), btn_2528, Call(mt_34, V.Undef, Lit(ref _sh[293], _ln[293], ((V)(3D)), ((V)(6D)), ((V)(1D))))));
return default;
}, 1, "", true));
}, 1, "", true));
}, 10, "", true);
SetC(N_24, "luxCoffee", Fn((V _arrowThis2556, int _argc2549, V S_2555, V _a2552, V _a2553, V _a2554, V[] _rest2550) => {
return Lit(ref _sh[317], _ln[317], ((V)(132D)), ((V)(80D)), ((V)(41.2)), ((V)(96D)), Fn((V _arrowThis2564, int _argc2557, V P_2563, V _a2560, V _a2561, V _a2562, V[] _rest2558) => {
MC[] _mc2580 = _mc;
V o_2565 = default;
V R_2566 = default;
o_2565 = Arr();
R_2566 = Call(rng_50, V.Undef, ((V)("rococo")));
InvokeC(Arr(Arr(((V)((-46D))), ((V)((-22D)))), Arr(((V)(46D)), ((V)((-22D)))), Arr(((V)((-46D))), ((V)(22D))), Arr(((V)(46D)), ((V)(22D)))), "forEach", ref _mc2580[238], Fn((V _arrowThis2578, int _argc2567, V _a2569, V _a2570, V _a2571, V _a2572, V[] _rest2568) => {
MC[] _mc2579 = _mc;
V x_2575 = default;
V z_2577 = default;
{ V _t2573 = ListOf(_a2569);
{ V _t2574 = GetIdx(_t2573, 0D);
x_2575 = _t2574; }
{ V _t2576 = GetIdx(_t2573, 1D);
z_2577 = _t2576; }
}
return InvokeC(o_2565, "push", ref _mc2579[237], Call(ball_15, V.Undef, ((V)((ToNum(x_2575) * 1.06))), ((V)(0D)), ((V)((ToNum(z_2577) * 1.1))), ((V)(3.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[294], _ln[294], ((V)(4D)), ((V)(10D))))), Call(cyl_14, V.Undef, x_2575, ((V)(3D)), z_2577, ((V)(2.8)), ((V)(28D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[295], _ln[295], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(7D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(25D)), ((V)(0D)), ((V)(1.6))), Arr(((V)(28D)), ((V)(0D)), ((V)(1.3))))))));
}, 1, "", true));
InvokeC(o_2565, "push", ref _mc2580[239], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(54D)), ((V)(7D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[296], _ln[296], ((V)(30D)), ((V)(30D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(0D)), ((V)(10D)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[297], _ln[297], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.4))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))))))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(30.6))), Arr(((V)(0D)), ((V)((-30.6))))), "forEach", ref _mc2580[241], Fn((V _arrowThis2592, int _argc2581, V _a2583, V _a2584, V _a2585, V _a2586, V[] _rest2582) => {
MC[] _mc2593 = _mc;
V x_2589 = default;
V z_2591 = default;
{ V _t2587 = ListOf(_a2583);
{ V _t2588 = GetIdx(_t2587, 0D);
x_2589 = _t2588; }
{ V _t2590 = GetIdx(_t2587, 1D);
z_2591 = _t2590; }
}
return PushC(o_2565, ref _mc2593[240], Call(ball_15, V.Undef, x_2589, ((V)(27D)), z_2591, ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[298], _ln[298], ((V)(0.7)), ((V)(0.35)), ((V)(4D)), ((V)(12D))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-54D))), ((V)(0D))), Arr(((V)(54D)), ((V)(0D)))), "forEach", ref _mc2580[243], Fn((V _arrowThis2605, int _argc2594, V _a2596, V _a2597, V _a2598, V _a2599, V[] _rest2595) => {
MC[] _mc2606 = _mc;
V x_2602 = default;
V z_2604 = default;
{ V _t2600 = ListOf(_a2596);
{ V _t2601 = GetIdx(_t2600, 0D);
x_2602 = _t2601; }
{ V _t2603 = GetIdx(_t2600, 1D);
z_2604 = _t2603; }
}
return PushC(o_2565, ref _mc2606[242], Call(ball_15, V.Undef, x_2602, ((V)(28D)), z_2604, ((V)(4.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[299], _ln[299], ((V)(0.35)), ((V)(0.8)), ((V)(4D)), ((V)(10D))))));
}, 1, "", true));
InvokeC(o_2565, "push", ref _mc2580[244], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(35D)), ((V)(0D)), ((V)(62D)), ((V)(1.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[300], _ln[300], ((V)(36D)), ((V)(32D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(36.4)), ((V)(0D)), ((V)(61D)), ((V)(4.4)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[301], _ln[301], ((V)(35D)), ((V)(32D))))));
Call(veins_79, V.Undef, o_2565, R_2566, ((V)(0D)), ((V)(40.85)), ((V)(0D)), ((V)(100D)), ((V)(56D)), ((V)(7D)));
InvokeC(o_2565, "push", ref _mc2580[245], Call(cyl_14, V.Undef, ((V)((-20D))), ((V)(40.8)), ((V)((-2D))), ((V)(18D)), ((V)(1.2)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[302], _ln[302], ((V)(11D)), ((V)(20D))))), Call(arcW_18, V.Undef, ((V)((-20D))), ((V)(42D)), ((V)((-2D))), ((V)(18D)), ((V)(11D)), ((V)(1D)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[303], _ln[303], ((V)(20D))))));
InvokeC(o_2565, "push", ref _mc2580[246], Call(cyl_14, V.Undef, ((V)((-24D))), ((V)(42D)), ((V)((-4D))), ((V)(5.4)), ((V)(9D)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[304], _ln[304], ((V)(16D)), ((V)(0.38)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.42))))))), Call(cyl_14, V.Undef, ((V)((-24D))), ((V)(42.3)), ((V)((-4D))), ((V)(4.8)), ((V)(5.2)), ((V)("#b8692a")), Lit(ref _sh[305], _ln[305], ((V)(14D)), ((V)(0.85)))), Call(cyl_14, V.Undef, ((V)((-24D))), ((V)(51D)), ((V)((-4D))), ((V)(1.7)), ((V)(5D)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[306], _ln[306], ((V)(10D)), ((V)(0.45))))), Call(ball_15, V.Undef, ((V)((-24D))), ((V)(55.6)), ((V)((-4D))), ((V)(2.4)), ((V)("#e8f6ff")), Call(cer_36, V.Undef, Lit(ref _sh[307], _ln[307], ((V)(4D)), ((V)(0.7))))));
InvokeC(Arr(Arr(((V)((-12D))), ((V)(2D))), Arr(((V)((-16D))), ((V)(5D)))), "forEach", ref _mc2580[248], Fn((V _arrowThis2618, int _argc2607, V _a2609, V _a2610, V _a2611, V _a2612, V[] _rest2608) => {
MC[] _mc2619 = _mc;
V x_2615 = default;
V z_2617 = default;
{ V _t2613 = ListOf(_a2609);
{ V _t2614 = GetIdx(_t2613, 0D);
x_2615 = _t2614; }
{ V _t2616 = GetIdx(_t2613, 1D);
z_2617 = _t2616; }
}
return InvokeC(o_2565, "push", ref _mc2619[247], Call(cyl_14, V.Undef, x_2615, ((V)(42D)), z_2617, ((V)(2.8)), ((V)(5.6)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[308], _ln[308], ((V)(12D)), ((V)(0.35)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(5.6)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, x_2615, ((V)(42.3)), z_2617, ((V)(2.4)), ((V)(2.2)), ((V)("#b8692a")), Lit(ref _sh[309], _ln[309], ((V)(12D)), ((V)(0.85)))));
}, 1, "", true));
InvokeC(o_2565, "push", ref _mc2580[249], Call(cyl_14, V.Undef, ((V)(22D)), ((V)(40.8)), ((V)((-4D))), ((V)(6D)), ((V)(12D)), IVORY_77, Call(cer_36, V.Undef, Lit(ref _sh[310], _ln[310], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(12D)), ((V)(0D)), ((V)(0.6))))))), Call(cyl_14, V.Undef, ((V)(22D)), ((V)(52.8)), ((V)((-4D))), ((V)(4.4)), ((V)(1.2)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[311], _ln[311], ((V)(14D))))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D)), ((V)("#c8243a"))), Arr(((V)((-4D))), ((V)(3D)), ((V)("#f6a8c4"))), Arr(((V)(4D)), ((V)(2D)), ((V)("#fff2f6"))), Arr(((V)((-2D))), ((V)((-4D))), ((V)("#e94a6a"))), Arr(((V)(3D)), ((V)((-3D))), ((V)("#f6a8c4"))), Arr(((V)(0D)), ((V)(1D)), ((V)("#c8243a")))), "forEach", ref _mc2580[251], Fn((V _arrowThis2634, int _argc2620, V _a2622, V i_2626, V _a2624, V _a2625, V[] _rest2621) => {
MC[] _mc2635 = _mc;
V dx_2629 = default;
V dz_2631 = default;
V cc_2633 = default;
{ V _t2627 = ListOf(_a2622);
{ V _t2628 = GetIdx(_t2627, 0D);
dx_2629 = _t2628; }
{ V _t2630 = GetIdx(_t2627, 1D);
dz_2631 = _t2630; }
{ V _t2632 = GetIdx(_t2627, 2D);
cc_2633 = _t2632; }
}
return PushC(o_2565, ref _mc2635[250], Call(ball_15, V.Undef, Add(((V)(22D)), dx_2629), ((V)(((54D + (SEqN(i_2626, 5D) ? 5D : 0D)) + ((ToNum(i_2626) % 2D) * 2D)))), Add(((V)((-4D))), dz_2631), ((V)(3D)), cc_2633, Lit(ref _sh[312], _ln[312], ((V)(4D)), ((V)(10D)))));
}, 2, "", true));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2643, int _argc2636, V i_2642, V _a2639, V _a2640, V _a2641, V[] _rest2637) => {
MC[] _mc2645 = _mc;
double a_2644 = 0;
a_2644 = (((ToNum(i_2642) / 5D) * 2D) * PI_31);
PushC(o_2565, ref _mc2645[252], Call(ball_15, V.Undef, ((V)((22D + (FdLibm.Cos(a_2644) * 7D)))), ((V)(54D)), ((V)(((-4D) + (FdLibm.Sin(a_2644) * 6D)))), ((V)(2.4)), ((V)("#4f8a3a")), Lit(ref _sh[313], _ln[313], ((V)(1.6)), ((V)(0.3)), ((V)(2D)), ((V)(8D)), ((V)(a_2644)))));
return default;
}, 1, "", true));
InvokeC(o_2565, "push", ref _mc2580[253], Call(box_12, V.Undef, ((V)(30D)), ((V)(40.8)), ((V)(14D)), ((V)(22D)), ((V)(2.6)), ((V)(15D)), ((V)("#1f4f3e")), Lit(ref _sh[314], _ln[314], ((V)(1D)), ((V)("paint")), ((V)(0.25)))), Call(box_12, V.Undef, ((V)(30D)), ((V)(43.4)), ((V)(14D)), ((V)(20D)), ((V)(2.2)), ((V)(14D)), VEL_75, Lit(ref _sh[315], _ln[315], ((V)(1D)), ((V)("paint")), ((V)(0.1)))));
return o_2565;
return default;
}, 1, "build", true), Fn((V _arrowThis2653, int _argc2646, V c_2652, V _a2649, V _a2650, V _a2651, V[] _rest2647) => {
MC[] _mc2654 = _mc;
return Lit(ref _sh[316], _ln[316], InvokeC(Arr(Call(spark_52, V.Undef, c_2652, ((V)((-24D))), ((V)(50D)), ((V)((-4D))), ((V)(0.6)), ((V)(0D)), ((V)("#ffffff"))), Call(spark_52, V.Undef, c_2652, ((V)(0D)), ((V)(38D)), ((V)(36D)), ((V)(0.7)), ((V)((-0.9))), ((V)("#fff1c4"))), Call(spark_52, V.Undef, c_2652, ((V)((-46D))), ((V)(32D)), ((V)(24D)), ((V)(0.6)), ((V)((-1.4))), ((V)("#fff1c4")))), "join", ref _mc2654[254], ((V)(""))));
}, 1, "fx", true));
}, 1, "", true), ref _ic528[98]);
SetC(N_24, "luxPatis", Fn((V _arrowThis2662, int _argc2655, V S_2661, V _a2658, V _a2659, V _a2660, V[] _rest2656) => {
return Lit(ref _sh[349], _ln[349], ((V)(128D)), ((V)(60D)), Fn((V _arrowThis2669, int _argc2663, V _a2665, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
return Lit(ref _sh[318], _ln[318], ((V)(74D)), ((V)(64D)), ((V)("url(#gWarm)")));
}, 0, "glow", true), Fn((V _arrowThis2677, int _argc2670, V P_2676, V _a2673, V _a2674, V _a2675, V[] _rest2671) => {
MC[] _mc2686 = _mc;
V o_2678 = default;
V R_2679 = default;
double Y_2680 = 0;
double W_2681 = 0;
double D_2682 = 0;
V cake_2683 = default;
V MAC_2684 = default;
V croissant_2685 = default;
o_2678 = Arr();
R_2679 = Call(rng_50, V.Undef, ((V)("patis")));
Y_2680 = 42D;
W_2681 = 112D;
D_2682 = 44D;
InvokeC(o_2678, "push", ref _mc2686[255], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(120D)), ((V)(4D)), ((V)(54D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[319], _ln[319], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(116D)), ((V)((Y_2680 - 6D))), ((V)(52D)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[320], _ln[320], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2680 - 2D))), ((V)(0D)), ((V)(120D)), ((V)(2D)), ((V)(56D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[321], _ln[321], ((V)(2D))))));
Call(veins_79, V.Undef, o_2678, R_2679, ((V)(0D)), ((V)(20D)), ((V)(26.2)), ((V)(100D)), ((V)(0.1)), ((V)(0D)));
InvokeC(Arr(((V)((-38D))), ((V)(0D)), ((V)(38D))), "forEach", ref _mc2686[257], Fn((V _arrowThis2694, int _argc2687, V x_2693, V _a2690, V _a2691, V _a2692, V[] _rest2688) => {
MC[] _mc2695 = _mc;
return InvokeC(o_2678, "push", ref _mc2695[256], Call(slab_16, V.Undef, x_2693, ((V)(9D)), ((V)(26.4)), ((V)(32D)), ((V)((Y_2680 - 18D))), ((V)(0.8)), ((V)("#f8f5ef")), Call(cer_36, V.Undef, Lit(ref _sh[322], _ln[322], ((V)(2D))))), Call(box_12, V.Undef, x_2693, ((V)(9D)), ((V)(26.9)), ((V)(32D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[323], _ln[323], ((V)(0D)), ((V)(1D))))), Call(box_12, V.Undef, x_2693, ((V)((Y_2680 - 9D))), ((V)(26.9)), ((V)(32D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[324], _ln[324], ((V)(0D)), ((V)(1D))))), Call(ball_15, V.Undef, x_2693, ((V)((Y_2680 - 16D))), ((V)(27.2)), ((V)(2.2)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[325], _ln[325], ((V)(0.5)), ((V)(3D))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc2686[259], Fn((V _arrowThis2707, int _argc2696, V _a2698, V _a2699, V _a2700, V _a2701, V[] _rest2697) => {
MC[] _mc2708 = _mc;
V a_2704 = default;
V b_2706 = default;
{ V _t2702 = ListOf(_a2698);
{ V _t2703 = GetIdx(_t2702, 0D);
a_2704 = _t2703; }
{ V _t2705 = GetIdx(_t2702, 1D);
b_2706 = _t2705; }
}
return PushC(o_2678, ref _mc2708[258], Call(cyl_14, V.Undef, ((V)(((ToNum(a_2704) * W_2681) / 2D))), ((V)(Y_2680)), ((V)(((ToNum(b_2706) * D_2682) / 2D))), ((V)(1.6)), ((V)(54D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[326], _ln[326], ((V)(8D))))));
}, 1, "", true));
cake_2683 = Fn((V _arrowThis2719, int _argc2709, V x_2715, V z_2716, V c1_2717, V c2_2718, V[] _rest2710) => {
MC[] _mc2720 = _mc;
InvokeC(o_2678, "push", ref _mc2720[260], Call(cyl_14, V.Undef, x_2715, ((V)(Y_2680)), z_2716, ((V)(10D)), ((V)(1D)), ((V)("#f4f1ea")), Call(cer_36, V.Undef, Lit(ref _sh[327], _ln[327], ((V)(16D))))), Call(cyl_14, V.Undef, x_2715, ((V)((Y_2680 + 1D))), z_2716, ((V)(8.4)), ((V)(8D)), c1_2717, Call(pt_38, V.Undef, Lit(ref _sh[328], _ln[328], ((V)(18D))))), Call(cyl_14, V.Undef, x_2715, ((V)((Y_2680 + 9D))), z_2716, ((V)(8.4)), ((V)(1.2)), c2_2718, Call(pt_38, V.Undef, Lit(ref _sh[329], _ln[329], ((V)(18D))))));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis2728, int _argc2721, V i_2727, V _a2724, V _a2725, V _a2726, V[] _rest2722) => {
MC[] _mc2730 = _mc;
double a_2729 = 0;
a_2729 = (((ToNum(i_2727) / 6D) * 2D) * PI_31);
PushC(o_2678, ref _mc2730[261], Call(ball_15, V.Undef, Add(x_2715, ((V)((FdLibm.Cos(a_2729) * 6D)))), ((V)((Y_2680 + 10.2))), Add(z_2716, ((V)((FdLibm.Sin(a_2729) * 6D)))), ((V)(1.6)), ((V)("#ffffff")), Lit(ref _sh[330], _ln[330], ((V)(0.8)), ((V)(3D)), ((V)(6D)))));
return default;
}, 1, "", true));
InvokeSpread(o_2678, "push", new ArrBuilder().Spread(Call(straw_66, V.Undef, x_2715, ((V)((Y_2680 + 10.6))), z_2716, ((V)(0.75)))).V);
return default;
}, 4, "", true);
Call(cake_2683, V.Undef, ((V)((-34D))), ((V)((-4D))), ((V)("#6b3a22")), ((V)("#3a2010")));
Call(cake_2683, V.Undef, ((V)(32D)), ((V)((-4D))), ((V)("#fdf3f0")), ((V)("#f6c6d2")));
InvokeC(o_2678, "push", ref _mc2686[262], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(Y_2680)), ((V)(0D)), ((V)(12D)), ((V)(3D)), ((V)("#e0a85a")), Call(pt_38, V.Undef, Lit(ref _sh[331], _ln[331], ((V)(20D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((Y_2680 + 3D))), ((V)(0D)), ((V)(10.4)), ((V)(0.6)), ((V)("#fff2c8")), Lit(ref _sh[332], _ln[332], ((V)(18D)))));
Call(rep_39, V.Undef, ((V)(9D)), Fn((V _arrowThis2738, int _argc2731, V i_2737, V _a2734, V _a2735, V _a2736, V[] _rest2732) => {
double a_2739 = 0;
a_2739 = (((ToNum(i_2737) / 9D) * 2D) * PI_31);
InvokeSpread(o_2678, "push", new ArrBuilder().Spread(Call(straw_66, V.Undef, ((V)((FdLibm.Cos(a_2739) * 6.6))), ((V)((Y_2680 + 3.4))), ((V)((FdLibm.Sin(a_2739) * 6.6))), ((V)(0.7)))).V);
return default;
}, 1, "", true));
InvokeSpread(o_2678, "push", new ArrBuilder().Spread(Call(straw_66, V.Undef, ((V)(0D)), ((V)((Y_2680 + 3.4))), ((V)(0D)), ((V)(0.8)))).V);
InvokeC(o_2678, "push", ref _mc2686[263], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2680 + 18D))), ((V)(0D)), ((V)((W_2681 - 2D))), ((V)(0.8)), ((V)((D_2682 - 2D))), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[333], _ln[333], ((V)(1D)), ((V)(0.35))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2680 + 36D))), ((V)(0D)), ((V)((W_2681 - 2D))), ((V)(0.8)), ((V)((D_2682 - 2D))), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[334], _ln[334], ((V)(1D)), ((V)(0.35))))));
MAC_2684 = Arr(((V)("#f6a8c4")), ((V)("#a6e0c8")), ((V)("#c9a6f0")), ((V)("#ffd66b")), ((V)("#f6c69a")), ((V)("#bfe4ff")));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2747, int _argc2740, V j_2746, V _a2743, V _a2744, V _a2745, V[] _rest2741) => {
return Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis2755, int _argc2748, V i_2754, V _a2751, V _a2752, V _a2753, V[] _rest2749) => {
MC[] _mc2759 = _mc;
double x_2756 = 0;
double z_2757 = 0;
V cc_2758 = default;
x_2756 = ((-36D) + (ToNum(i_2754) * 14.4));
z_2757 = ((-10D) + (ToNum(j_2746) * 10D));
cc_2758 = GetIdx(MAC_2684, (ToNum(Add(i_2754, ((V)((ToNum(j_2746) * 2D))))) % 6D));
InvokeC(o_2678, "push", ref _mc2759[264], Call(cyl_14, V.Undef, ((V)(x_2756)), ((V)((Y_2680 + 18.8))), ((V)(z_2757)), ((V)(3.4)), ((V)(1.6)), cc_2758, Call(pt_38, V.Undef, Lit(ref _sh[335], _ln[335], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)(x_2756)), ((V)((Y_2680 + 20.4))), ((V)(z_2757)), ((V)(3D)), ((V)(1D)), ((V)("#fff6ea")), Lit(ref _sh[336], _ln[336], ((V)(12D)))), Call(cyl_14, V.Undef, ((V)(x_2756)), ((V)((Y_2680 + 21.4))), ((V)(z_2757)), ((V)(3.4)), ((V)(1.8)), cc_2758, Call(pt_38, V.Undef, Lit(ref _sh[337], _ln[337], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(1.8)), ((V)(0D)), ((V)(0.82))))))));
return default;
}, 1, "", true));
}, 1, "", true));
croissant_2685 = Fn((V _arrowThis2769, int _argc2760, V x_2766, V z_2767, V yw_2768, V _a2765, V[] _rest2761) => {
return Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2777, int _argc2770, V i_2776, V _a2773, V _a2774, V _a2775, V[] _rest2771) => {
MC[] _mc2780 = _mc;
double t_2778 = 0;
double r_2779 = 0;
t_2778 = ((ToNum(i_2776) - 2D) * 0.5);
r_2779 = 6D;
PushC(o_2678, ref _mc2780[265], Call(ball_15, V.Undef, Add(x_2766, ((V)((FdLibm.Sin(ToNum(Add(((V)(t_2778)), yw_2768))) * r_2779)))), ((V)((Y_2680 + 36.8))), Add(Add(z_2767, ((V)((((FdLibm.Cos(t_2778) * r_2779) - r_2779) * 0.8)))), ((V)((FdLibm.Cos(ToNum(yw_2768)) * 0D)))), ((V)((3.6 - (System.Math.Abs((ToNum(i_2776) - 2D)) * 0.9)))), ((V)((NumTruthy((ToNum(i_2776) % 2D)) ? "#d99a4a" : "#c8803a"))), Lit(ref _sh[338], _ln[338], ((V)(0.75)), ((V)(3D)), ((V)(10D)))));
return default;
}, 1, "", true));
}, 3, "", true);
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis2788, int _argc2781, V i_2787, V _a2784, V _a2785, V _a2786, V[] _rest2782) => {
return Call(croissant_2685, V.Undef, ((V)(((-36D) + (ToNum(i_2787) * 22D)))), ((V)((-4D))), ((V)(0D)));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2796, int _argc2789, V i_2795, V _a2792, V _a2793, V _a2794, V[] _rest2790) => {
MC[] _mc2797 = _mc;
return InvokeC(o_2678, "push", ref _mc2797[266], Call(box_12, V.Undef, ((V)(((-26D) + (ToNum(i_2795) * 22D)))), ((V)((Y_2680 + 36.8))), ((V)(10D)), ((V)(12D)), ((V)(4D)), ((V)(7D)), ((V)("#d9a35a")), Call(pt_38, V.Undef, Lit(ref _sh[339], _ln[339], ((V)(2D))))), Call(box_12, V.Undef, ((V)(((-26D) + (ToNum(i_2795) * 22D)))), ((V)((Y_2680 + 40.8))), ((V)(10D)), ((V)(2D)), ((V)(0.5)), ((V)(6D)), ((V)("#3a2010")), Lit(ref _sh[340], _ln[340], ((V)(0.3)), ((V)(1D)))));
}, 1, "", true));
PushC(o_2678, ref _mc2686[267], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2680 + 1D))), ((V)(0D)), ((V)(W_2681)), ((V)(53D)), ((V)(D_2682)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[341], _ln[341], ((V)(1D)), ((V)(0.13))))));
InvokeC(o_2678, "push", ref _mc2686[268], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2680 + 54D))), ((V)(0D)), ((V)((W_2681 + 8D))), ((V)(3D)), ((V)((D_2682 + 8D))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[342], _ln[342], ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2680 + 57D))), ((V)(0D)), ((V)((W_2681 + 4D))), ((V)(5D)), ((V)((D_2682 + 4D))), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[343], _ln[343], ((V)(2D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)((Y_2680 + 62D))), ((V)(0D)), ((V)(44D)), ((V)(10D)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[344], _ln[344], ((V)(5D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)((Y_2680 + 72D))), ((V)(0D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[345], _ln[345], ((V)(4D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2686[270], Fn((V _arrowThis2805, int _argc2798, V s_2804, V _a2801, V _a2802, V _a2803, V[] _rest2799) => {
MC[] _mc2806 = _mc;
return PushC(o_2678, ref _mc2806[269], Call(ball_15, V.Undef, ((V)((ToNum(s_2804) * 28D))), ((V)((Y_2680 + 62D))), ((V)(0D)), ((V)(2.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[346], _ln[346], ((V)(3D))))));
}, 1, "", true));
PushC(o_2678, ref _mc2686[271], Call(box_12, V.Undef, ((V)(0D)), ((V)((Y_2680 + 52.4))), ((V)(0D)), ((V)((W_2681 - 6D))), ((V)(1D)), ((V)(4D)), ((V)("#fff2b0")), Call(em_25, V.Undef, Lit(ref _sh[347], _ln[347], ((V)(0.5))))));
return o_2678;
return default;
}, 1, "build", true), Fn((V _arrowThis2814, int _argc2807, V c_2813, V _a2810, V _a2811, V _a2812, V[] _rest2808) => {
MC[] _mc2824 = _mc;
IC[] _ic2815 = _ic;
return Lit(ref _sh[348], _ln[348], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_45, V.Undef, GetC(c_2813, "p", ref _ic2815[99]), ((V)(1.6)), ((V)(113D)))).S("\"><text x=\"0\" y=\"0\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-style=\"italic\" font-weight=\"700\" font-size=\"5.4\" fill=\"#7f2030\">P\u00e2tisserie</text></g>").V(InvokeC(Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis2823, int _argc2816, V i_2822, V _a2819, V _a2820, V _a2821, V[] _rest2817) => {
return Call(spark_52, V.Undef, c_2813, ((V)(((-40D) + (ToNum(i_2822) * 26D)))), ((V)((60D + ((ToNum(i_2822) % 2D) * 18D)))), ((V)(22D)), ((V)(0.6)), ((V)(((-ToNum(i_2822)) * 0.5))), ((V)("#ffffff")));
}, 1, "", true)), "join", ref _mc2824[272], ((V)("")))).End())));
}, 1, "fx", true));
}, 1, "", true), ref _ic528[100]);
SetC(N_24, "luxRecliner", Fn((V _arrowThis2832, int _argc2825, V S_2831, V _a2828, V _a2829, V _a2830, V[] _rest2826) => {
MC[] _mc2854 = _mc;
double n_2833 = 0;
double SW_2834 = 0;
double AW_2835 = 0;
double Wd_2836 = 0;
V xs_2837 = default;
n_2833 = 3D;
SW_2834 = 60D;
AW_2835 = 16D;
Wd_2836 = ((n_2833 * SW_2834) + ((n_2833 + 1D) * AW_2835));
xs_2837 = Call(rep_39, V.Undef, ((V)(n_2833)), Fn((V _arrowThis2845, int _argc2838, V i_2844, V _a2841, V _a2842, V _a2843, V[] _rest2839) => {
return ((V)((((((-Wd_2836) / 2D) + AW_2835) + (SW_2834 / 2D)) + (ToNum(i_2844) * (SW_2834 + AW_2835)))));
}, 1, "", true));
return Lit(ref _sh[367], _ln[367], ((V)((Wd_2836 + 6D))), ((V)(104D)), ((V)("sit")), InvokeC(xs_2837, "map", ref _mc2854[273], Fn((V _arrowThis2853, int _argc2846, V x_2852, V _a2849, V _a2850, V _a2851, V[] _rest2847) => {
return Lit(ref _sh[350], _ln[350], x_2852, ((V)(6D)), ((V)(44D)));
}, 1, "", true)), Fn((V _arrowThis2862, int _argc2855, V P_2861, V _a2858, V _a2859, V _a2860, V[] _rest2856) => {
MC[] _mc2867 = _mc;
V o_2863 = default;
V v_2864 = default;
V vL_2865 = default;
V vD_2866 = default;
o_2863 = Arr();
v_2864 = VEL_75;
vL_2865 = Call(shade_21, V.Undef, VEL_75, ((V)(1.12)));
vD_2866 = VELD_76;
InvokeC(o_2863, "push", ref _mc2867[274], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_2836 + 6D))), ((V)(6D)), ((V)(98D)), ((V)("#1d1d20")), Lit(ref _sh[351], _ln[351], ((V)(2D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.4)), ((V)(48.6)), ((V)(Wd_2836)), ((V)(1.4)), ((V)(1D)), ((V)("#ffd66b")), Call(em_25, V.Undef, Lit(ref _sh[352], _ln[352], ((V)(0.4))))));
InvokeC(xs_2837, "forEach", ref _mc2867[280], Fn((V _arrowThis2875, int _argc2868, V x_2874, V _a2871, V _a2872, V _a2873, V[] _rest2869) => {
MC[] _mc2876 = _mc;
InvokeC(o_2863, "push", ref _mc2876[275], Call(box_12, V.Undef, x_2874, ((V)(6D)), ((V)(4D)), ((V)(SW_2834)), ((V)(26D)), ((V)(86D)), vD_2866, Call(fb_37, V.Undef, Lit(ref _sh[353], _ln[353], ((V)(6D))))), Call(seatC_54, V.Undef, x_2874, ((V)(32D)), ((V)(8D)), ((V)((SW_2834 - 4D))), ((V)(10D)), ((V)(62D)), vL_2865), Call(box_12, V.Undef, x_2874, ((V)(8D)), ((V)(47.4)), ((V)((SW_2834 - 6D))), ((V)(22D)), ((V)(3D)), vD_2866, Call(fb_37, V.Undef, Lit(ref _sh[354], _ln[354], ((V)(6D))))));
InvokeC(o_2863, "push", ref _mc2876[276], Call(slab_16, V.Undef, x_2874, ((V)(6D)), ((V)((-38D))), ((V)(SW_2834)), ((V)(82D)), ((V)(16D)), v_2864, Call(fb_37, V.Undef, Lit(ref _sh[355], _ln[355], ((V)(14D)), ((V)(0D))))), Call(backC_55, V.Undef, x_2874, ((V)(32D)), ((V)(84D)), ((V)((-30D))), ((V)((-18D))), ((V)((SW_2834 - 8D))), vL_2865));
InvokeC(Arr(((V)(0.3)), ((V)(0.55))), "forEach", ref _mc2876[278], Fn((V _arrowThis2884, int _argc2877, V t_2883, V _a2880, V _a2881, V _a2882, V[] _rest2878) => {
MC[] _mc2885 = _mc;
return PushC(o_2863, ref _mc2885[277], Call(slabX_17, V.Undef, x_2874, ((V)((32D + (52D * ToNum(t_2883))))), ((V)((-17.6))), ((V)((SW_2834 - 14D))), ((V)(0.8)), ((V)(0.8)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[356], _ln[356], ((V)(0.3)), ((V)(1D))))));
}, 1, "", true));
InvokeC(o_2863, "push", ref _mc2876[279], Call(pillowZ_20, V.Undef, x_2874, ((V)(76D)), ((V)((-14D))), ((V)((SW_2834 - 22D))), ((V)(14D)), ((V)(8D)), Call(shade_21, V.Undef, VEL_75, ((V)(1.25)))), Call(slabX_17, V.Undef, x_2874, ((V)(86.4)), ((V)((-36D))), ((V)((SW_2834 - 10D))), ((V)(1.4)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[357], _ln[357], ((V)(0.6))))), Call(box_12, V.Undef, ((V)((ToNum(x_2874) - 6D))), ((V)(26D)), ((V)(48D)), ((V)(12D)), ((V)(2.6)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[358], _ln[358], ((V)(0.6)), ((V)(1D))))));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)((n_2833 + 1D))), Fn((V _arrowThis2893, int _argc2886, V i_2892, V _a2889, V _a2890, V _a2891, V[] _rest2887) => {
MC[] _mc2895 = _mc;
double x_2894 = 0;
x_2894 = ((((-Wd_2836) / 2D) + (AW_2835 / 2D)) + (ToNum(i_2892) * (SW_2834 + AW_2835)));
InvokeC(o_2863, "push", ref _mc2895[281], Call(box_12, V.Undef, ((V)(x_2894)), ((V)(6D)), ((V)(2D)), ((V)(AW_2835)), ((V)(40D)), ((V)(92D)), v_2864, Call(fb_37, V.Undef, Lit(ref _sh[359], _ln[359], ((V)(6D))))), Call(box_12, V.Undef, ((V)(x_2894)), ((V)(46D)), ((V)(2D)), ((V)((AW_2835 + 2D))), ((V)(3D)), ((V)(94D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[360], _ln[360], ((V)(2D))))), Call(arcW_18, V.Undef, ((V)(x_2894)), ((V)(49D)), ((V)(30D)), ((V)(5D)), ((V)(5D)), ((V)(1D)), ((V)(1.6)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[361], _ln[361], ((V)(14D))))), Call(cyl_14, V.Undef, ((V)(x_2894)), ((V)(49D)), ((V)(30D)), ((V)(4D)), ((V)(0.4)), ((V)("#1d1d20")), Lit(ref _sh[362], _ln[362], ((V)(12D)))));
if ((SEqN(i_2892, 1D) || SEqN(i_2892, 2D))) {
Call(bucket_71, V.Undef, o_2863, ((V)(x_2894)), ((V)(49.4)), ((V)(30D)), ((V)(4.4)), ((V)(9D)), ((V)(JsStrBuf.Begin().S("rc").V(i_2892).End())));
} else {
InvokeC(o_2863, "push", ref _mc2895[282], Call(cyl_14, V.Undef, ((V)(x_2894)), ((V)(49.4)), ((V)(30D)), ((V)(3.4)), ((V)(10D)), ((V)("#d9363b")), Call(pt_38, V.Undef, Lit(ref _sh[363], _ln[363], ((V)(12D))))), Call(cyl_14, V.Undef, ((V)(x_2894)), ((V)(59.4)), ((V)(30D)), ((V)(3.6)), ((V)(1.2)), ((V)("#ffffff")), Lit(ref _sh[364], _ln[364], ((V)(12D)))), Call(cyl_14, V.Undef, ((V)((x_2894 + 1D))), ((V)(60.6)), ((V)(30D)), ((V)(0.5)), ((V)(6D)), ((V)("#ffffff")), Lit(ref _sh[365], _ln[365], ((V)(4D)))));
}
return default;
}, 1, "", true));
return o_2863;
return default;
}, 1, "build", true), Fn((V _arrowThis2903, int _argc2896, V c_2902, V _a2899, V _a2900, V _a2901, V[] _rest2897) => {
MC[] _mc2912 = _mc;
return Lit(ref _sh[366], _ln[366], InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2911, int _argc2904, V i_2910, V _a2907, V _a2908, V _a2909, V[] _rest2905) => {
return Call(spark_52, V.Undef, c_2902, ((V)(((-60D) + (ToNum(i_2910) * 60D)))), ((V)(48D)), ((V)(46D)), ((V)(0.6)), ((V)(((-ToNum(i_2910)) * 0.7))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _mc2912[283], ((V)(""))));
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic528[101]);
SetC(N_24, "luxTub", Fn((V _arrowThis2920, int _argc2913, V S_2919, V _a2916, V _a2917, V _a2918, V[] _rest2914) => {
return Lit(ref _sh[387], _ln[387], ((V)(120D)), ((V)(64D)), ((V)("sit")), Arr(Lit(ref _sh[368], _ln[368], ((V)(4D)), ((V)(0D)), ((V)(30D)))), Fn((V _arrowThis2928, int _argc2921, V P_2927, V _a2924, V _a2925, V _a2926, V[] _rest2922) => {
MC[] _mc2953 = _mc;
V o_2929 = default;
V R_2930 = default;
o_2929 = Arr();
InvokeC(Arr(Arr(((V)((-34D))), ((V)((-14D)))), Arr(((V)(34D)), ((V)((-14D)))), Arr(((V)((-34D))), ((V)(14D))), Arr(((V)(34D)), ((V)(14D)))), "forEach", ref _mc2953[286], Fn((V _arrowThis2942, int _argc2931, V _a2933, V _a2934, V _a2935, V _a2936, V[] _rest2932) => {
MC[] _mc2943 = _mc;
V x_2939 = default;
V z_2941 = default;
{ V _t2937 = ListOf(_a2933);
{ V _t2938 = GetIdx(_t2937, 0D);
x_2939 = _t2938; }
{ V _t2940 = GetIdx(_t2937, 1D);
z_2941 = _t2940; }
}
PushC(o_2929, ref _mc2943[284], Call(cyl_14, V.Undef, x_2939, ((V)(3D)), z_2941, ((V)(3D)), ((V)(9D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[369], _ln[369], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(9D)), ((V)(0D)), ((V)(1.2))))))));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis2951, int _argc2944, V i_2950, V _a2947, V _a2948, V _a2949, V[] _rest2945) => {
MC[] _mc2952 = _mc;
return PushC(o_2929, ref _mc2952[285], Call(ball_15, V.Undef, Add(x_2939, ((V)(((ToNum(i_2950) - 1D) * 2.6)))), ((V)(0D)), Add(z_2941, ((V)((Sign(ToNum(z_2941)) * 2.4)))), ((V)(1.8)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[370], _ln[370], ((V)(0.8)), ((V)(3D)), ((V)(8D))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(o_2929, "push", ref _mc2953[287], Call(solid_11, V.Undef, Lit(ref _sh[371], _ln[371], ((V)("y")), ((V)("el")), Arr(((V)(0D)), ((V)(0D))), ((V)(47D)), ((V)(25D)), ((V)(32D)), Arr(Arr(((V)(10D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(26D)), ((V)(0D)), ((V)(0.98))), Arr(((V)(33D)), ((V)(0D)), ((V)(1D)))), VEL_75, ((V)("paint")))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(0D)), ((V)(48.4)), ((V)(26.4)), ((V)(4.4)), ((V)(2D)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[372], _ln[372], ((V)(32D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(33.4)), ((V)(0D)), ((V)(43D)), ((V)(1.2)), ((V)("#a9dcef")), Lit(ref _sh[373], _ln[373], ((V)(21.6)), ((V)(30D)), ((V)(0.92)))));
Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis2961, int _argc2954, V i_2960, V _a2957, V _a2958, V _a2959, V[] _rest2955) => {
MC[] _mc2963 = _mc;
double a_2962 = 0;
a_2962 = (PI_31 * (0.1 + (ToNum(i_2960) * 0.27)));
PushC(o_2929, ref _mc2963[288], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_2962) * 46D))), ((V)(22D)), ((V)((FdLibm.Sin(a_2962) * 25D))), ((V)(2.2)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[374], _ln[374], ((V)(0.5)), ((V)(0.5)), ((V)(3D)), ((V)(8D))))));
return default;
}, 1, "", true));
R_2930 = Call(rng_50, V.Undef, ((V)("foam")));
Call(rep_39, V.Undef, ((V)(18D)), Fn((V _arrowThis2971, int _argc2964, V i_2970, V _a2967, V _a2968, V _a2969, V[] _rest2965) => {
MC[] _mc2974 = _mc;
double a_2972 = 0;
double t_2973 = 0;
a_2972 = ((ToNum(Call(R_2930, V.Undef)) * 2D) * PI_31);
t_2973 = (0.3 + (ToNum(Call(R_2930, V.Undef)) * 0.6));
PushC(o_2929, ref _mc2974[289], Call(ball_15, V.Undef, ((V)((10D + ((FdLibm.Cos(a_2972) * 30D) * t_2973)))), ((V)(33.6)), ((V)(((FdLibm.Sin(a_2972) * 15D) * t_2973))), ((V)((2.4 + (ToNum(Call(R_2930, V.Undef)) * 2.4)))), ((V)("#ffffff")), Lit(ref _sh[375], _ln[375], ((V)(0.65)), ((V)(3D)), ((V)(10D)))));
return default;
}, 1, "", true));
InvokeSpread(o_2929, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)((-50D))), ((V)(0D)), ((V)(0D)), ((V)(2.2)), ((V)(46D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[376], _ln[376], ((V)(10D)))))).Add(Call(box_12, V.Undef, ((V)((-45D))), ((V)(44D)), ((V)(0D)), ((V)(10D)), ((V)(2.4)), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[377], _ln[377], ((V)(1D)))))).Add(Call(cyl_14, V.Undef, ((V)((-40D))), ((V)(40D)), ((V)(0D)), ((V)(1.6)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[378], _ln[378], ((V)(8D)))))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc2953[290], Fn((V _arrowThis2982, int _argc2975, V s_2981, V _a2978, V _a2979, V _a2980, V[] _rest2976) => {
return Call(ball_15, V.Undef, ((V)((-50D))), ((V)(40D)), ((V)((ToNum(s_2981) * 4D))), ((V)(2D)), ((V)("#fffaf1")), Call(cer_36, V.Undef, Lit(ref _sh[379], _ln[379], ((V)(3D)))));
}, 1, "", true))).Add(Call(cyl_14, V.Undef, ((V)((-50D))), ((V)(46D)), ((V)(0D)), ((V)(3D)), ((V)(1.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[380], _ln[380], ((V)(10D)))))).V);
InvokeC(o_2929, "push", ref _mc2953[291], Call(box_12, V.Undef, ((V)(16D)), ((V)(35.2)), ((V)(0D)), ((V)(10D)), ((V)(1.4)), ((V)(54D)), ((V)("#6b4226")), Call(wd_35, V.Undef, Lit(ref _sh[381], _ln[381], ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(16D)), ((V)(36.6)), ((V)((-12D))), ((V)(2.4)), ((V)(5D)), IVORY_77, Lit(ref _sh[382], _ln[382], ((V)(10D)))), Call(ball_15, V.Undef, ((V)(16D)), ((V)(41.6)), ((V)((-12D))), ((V)(1D)), ((V)("#ffd66b")), Call(em_25, V.Undef, Lit(ref _sh[383], _ln[383], ((V)(1.6))))), Call(box_12, V.Undef, ((V)(16D)), ((V)(36.6)), ((V)(8D)), ((V)(7D)), ((V)(1.6)), ((V)(9D)), ((V)("#2f4870")), Lit(ref _sh[384], _ln[384], ((V)(0.6)), ((V)("paint")))));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis2990, int _argc2983, V i_2989, V _a2986, V _a2987, V _a2988, V[] _rest2984) => {
MC[] _mc2991 = _mc;
return PushC(o_2929, ref _mc2991[292], Call(ball_15, V.Undef, ((V)(((-10D) + (ToNum(i_2989) * 8D)))), ((V)(34.6)), ((V)(((NumTruthy((ToNum(i_2989) % 2D)) ? 1D : (-1D)) * 6D))), ((V)(1.4)), ((V)("#c8243a")), Lit(ref _sh[385], _ln[385], ((V)(0.3)), ((V)(2D)), ((V)(6D)), ((V)(1D)))));
}, 1, "", true));
return o_2929;
return default;
}, 1, "build", true), Fn((V _arrowThis2999, int _argc2992, V c_2998, V _a2995, V _a2996, V _a2997, V[] _rest2993) => {
MC[] _mc3022 = _mc;
IC[] _ic3013 = _ic;
V f_3000 = default;
f_3000 = Call(steam_51, V.Undef, c_2998, ((V)((-6D))), ((V)(36D)), ((V)(0D)), ((V)(0.9)), ((V)(4D)));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis3008, int _argc3001, V i_3007, V _a3004, V _a3005, V _a3006, V[] _rest3002) => {
MC[] _mc3011 = _mc;
IC[] _ic3012 = _ic;
V a_3009 = default;
V d_3010 = default;
a_3009 = InvokeC(c_2998, "p", ref _mc3011[293], ((V)(((-12D) + (ToNum(i_3007) * 6D)))), ((V)(36D)), ((V)((((ToNum(i_3007) % 3D) - 1D) * 6D))));
d_3010 = InvokeC(((V)((2D + ((ToNum(i_3007) % 3D) * 0.4)))), "toFixed", ref _mc3011[294], ((V)(1D)));
f_3000 = ((V)(JsStrBuf.Begin().V(f_3000).S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(a_3009, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(a_3009, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(((1D + ((ToNum(i_3007) % 3D) * 0.5)) * ToNum(GetC(c_2998, "k", ref _ic3012[102]))))))).S("\" fill=\"#ffffff\" fill-opacity=\"0.25\" stroke=\"#ffffff\" stroke-width=\"0.4\">").V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_3009, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_3009, 1)) - (26D * ToNum(GetC(c_2998, "k", ref _ic3012[103])))))))).End())), d_3010, ((V)(((-ToNum(i_3007)) * 0.43))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_3010, ((V)(((-ToNum(i_3007)) * 0.43))))).S("</circle>").End()));
return default;
}, 1, "", true));
f_3000 = ((V)(JsStrBuf.Begin().V(f_3000).S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_2998, "p", ref _ic3013[104]), ((V)(34.7)))).S("\">").V(InvokeC(Call(rep_39, V.Undef, ((V)(2D)), Fn((V _arrowThis3021, int _argc3014, V i_3020, V _a3017, V _a3018, V _a3019, V[] _rest3015) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"-30\" cy=\"0\" rx=\"3\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.5\">").V(Call(an_40, V.Undef, ((V)("rx")), ((V)("2;12")), ((V)(2D)), ((V)((-ToNum(i_3020)))))).V(Call(an_40, V.Undef, ((V)("ry")), ((V)("1.4;8")), ((V)(2D)), ((V)((-ToNum(i_3020)))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.8;0")), ((V)(2D)), ((V)((-ToNum(i_3020)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc3022[295], ((V)("")))).S("</g>").End()));
return Lit(ref _sh[386], _ln[386], f_3000);
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic528[105]);
SetC(N_24, "luxVanity", Fn((V _arrowThis3030, int _argc3023, V S_3029, V _a3026, V _a3027, V _a3028, V[] _rest3024) => {
return Lit(ref _sh[413], _ln[413], ((V)(146D)), ((V)(54D)), Fn((V _arrowThis3038, int _argc3031, V P_3037, V _a3034, V _a3035, V _a3036, V[] _rest3032) => {
MC[] _mc3055 = _mc;
V o_3039 = default;
V ON_3040 = default;
V R_3041 = default;
o_3039 = Arr();
ON_3040 = ((V)("#26232b"));
R_3041 = Call(rng_50, V.Undef, ((V)("vanity")));
InvokeC(Arr(Arr(((V)((-64D))), ((V)((-18D)))), Arr(((V)(64D)), ((V)((-18D)))), Arr(((V)((-64D))), ((V)(18D))), Arr(((V)(64D)), ((V)(18D)))), "forEach", ref _mc3055[297], Fn((V _arrowThis3053, int _argc3042, V _a3044, V _a3045, V _a3046, V _a3047, V[] _rest3043) => {
MC[] _mc3054 = _mc;
V x_3050 = default;
V z_3052 = default;
{ V _t3048 = ListOf(_a3044);
{ V _t3049 = GetIdx(_t3048, 0D);
x_3050 = _t3049; }
{ V _t3051 = GetIdx(_t3048, 1D);
z_3052 = _t3051; }
}
return PushC(o_3039, ref _mc3054[296], Call(cyl_14, V.Undef, x_3050, ((V)(0D)), z_3052, ((V)(2.2)), ((V)(30D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[388], _ln[388], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(30D)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true));
Invoke(o_3039, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(128D)), ((V)(2D)), ((V)(40D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[389], _ln[389], ((V)(1D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(36D)), ((V)((-21.6))), ((V)(140D)), ((V)(64D)), ((V)(3D)), ON_3040, Lit(ref _sh[390], _ln[390], ((V)(2D)), ((V)("cer")))), Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(0D)), ((V)(140D)), ((V)(6D)), ((V)(46D)), ON_3040, Call(cer_36, V.Undef, Lit(ref _sh[391], _ln[391], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(29.4)), ((V)(0D)), ((V)(141.4)), ((V)(1.2)), ((V)(47.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[392], _ln[392], ((V)(2D))))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)(99.4)), ((V)((-22.6))), ((V)(142D)), ((V)(2D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[393], _ln[393], ((V)(1D))))));
Call(veins_79, V.Undef, o_3039, R_3041, ((V)(0D)), ((V)(36.05)), ((V)(0D)), ((V)(130D)), ((V)(40D)), ((V)(8D)), GOLD_27);
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc3055[300], Fn((V _arrowThis3063, int _argc3056, V x_3062, V _a3059, V _a3060, V _a3061, V[] _rest3057) => {
MC[] _mc3064 = _mc;
InvokeC(o_3039, "push", ref _mc3064[298], Call(cyl_14, V.Undef, x_3062, ((V)(36D)), ((V)(4D)), ((V)(13D)), ((V)(9D)), ((V)("#fbf8f2")), Call(cer_36, V.Undef, Lit(ref _sh[394], _ln[394], ((V)(22D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D))))))), Call(arcW_18, V.Undef, x_3062, ((V)(44.4)), ((V)(4D)), ((V)(13D)), ((V)(13D)), ((V)(1.4)), ((V)(0.6)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[395], _ln[395], ((V)(22D))))), Call(cyl_14, V.Undef, x_3062, ((V)(43.6)), ((V)(4D)), ((V)(11D)), ((V)(0.6)), ((V)("#bfe4f2")), Lit(ref _sh[396], _ln[396], ((V)(20D)), ((V)(0.9)))));
InvokeSpread(o_3039, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, x_3062, ((V)(36D)), ((V)((-16D))), ((V)(1.8)), ((V)(24D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[397], _ln[397], ((V)(8D)))))).Add(Call(box_12, V.Undef, x_3062, ((V)(58D)), ((V)((-11D))), ((V)(2.4)), ((V)(2.4)), ((V)(11D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[398], _ln[398], ((V)(1D)))))).Add(Call(cyl_14, V.Undef, x_3062, ((V)(54D)), ((V)((-6D))), ((V)(1.2)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[399], _ln[399], ((V)(6D)))))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc3064[299], Fn((V _arrowThis3072, int _argc3065, V s_3071, V _a3068, V _a3069, V _a3070, V[] _rest3066) => {
return Call(ball_15, V.Undef, Add(x_3062, ((V)((ToNum(s_3071) * 4D)))), ((V)(36D)), ((V)((-16D))), ((V)(1.8)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[400], _ln[400], ((V)(3D)))));
}, 1, "", true))).V);
InvokeSpread(o_3039, "push", new ArrBuilder().Add(Call(disc_19, V.Undef, x_3062, ((V)(74D)), ((V)((-21D))), ((V)(19D)), ((V)(1.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[401], _ln[401], ((V)(26D)))))).Add(Call(disc_19, V.Undef, x_3062, ((V)(74D)), ((V)((-19.6))), ((V)(17D)), ((V)(0.6)), ((V)("#d8eef5")), Call(cer_36, V.Undef, Lit(ref _sh[402], _ln[402], ((V)(24D)))))).Spread(Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis3080, int _argc3073, V i_3079, V _a3076, V _a3077, V _a3078, V[] _rest3074) => {
double a_3081 = 0;
a_3081 = (((ToNum(i_3079) / 8D) * 2D) * PI_31);
return Call(ball_15, V.Undef, Add(x_3062, ((V)((FdLibm.Cos(a_3081) * 19D)))), ((V)((74D + (FdLibm.Sin(a_3081) * 19D)))), ((V)((-19.6))), ((V)(1.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[403], _ln[403], ((V)(3D)), ((V)(8D)))));
return default;
}, 1, "", true))).V);
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-66D))), ((V)(0D)), ((V)(66D))), "forEach", ref _mc3055[302], Fn((V _arrowThis3089, int _argc3082, V x_3088, V _a3085, V _a3086, V _a3087, V[] _rest3083) => {
MC[] _mc3090 = _mc;
return InvokeC(o_3039, "push", ref _mc3090[301], Call(cyl_14, V.Undef, x_3088, ((V)(72D)), ((V)((-20D))), ((V)(1.4)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[404], _ln[404], ((V)(6D))))), Call(cyl_14, V.Undef, x_3088, ((V)(78D)), ((V)((-16D))), ((V)(3.6)), ((V)(7D)), ((V)("#fff6e2")), Lit(ref _sh[405], _ln[405], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D)))))), Call(ball_15, V.Undef, x_3088, ((V)(79D)), ((V)((-16D))), ((V)(1.6)), ((V)("#ffe9a0")), Call(em_25, V.Undef, Lit(ref _sh[406], _ln[406], ((V)(3D))))));
}, 1, "", true));
InvokeC(o_3039, "push", ref _mc3055[303], Call(cush_13, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(30D)), ((V)(6D)), ((V)(22D)), ((V)("#fffaf1"))), Call(cush_13, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(28D)), ((V)(5D)), ((V)(20D)), ((V)("#f6efe0"))), Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(12D)), ((V)(10D)), ((V)(1.6)), ((V)(7D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[407], _ln[407], ((V)(2D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(37.6)), ((V)(12D)), ((V)(3D)), ((V)("#f6a8c4")), Lit(ref _sh[408], _ln[408], ((V)(0.5)), ((V)(3D)))));
InvokeC(Arr(Arr(((V)((-8D))), ((V)(0D)), ((V)("#f6a8c4"))), Arr(((V)(8D)), ((V)((-4D))), ((V)("#d8a03a")))), "forEach", ref _mc3055[305], Fn((V _arrowThis3104, int _argc3091, V _a3093, V _a3094, V _a3095, V _a3096, V[] _rest3092) => {
MC[] _mc3105 = _mc;
V x_3099 = default;
V z_3101 = default;
V cc_3103 = default;
{ V _t3097 = ListOf(_a3093);
{ V _t3098 = GetIdx(_t3097, 0D);
x_3099 = _t3098; }
{ V _t3100 = GetIdx(_t3097, 1D);
z_3101 = _t3100; }
{ V _t3102 = GetIdx(_t3097, 2D);
cc_3103 = _t3102; }
}
return InvokeC(o_3039, "push", ref _mc3105[304], Call(cyl_14, V.Undef, x_3099, ((V)(36D)), ((V)((ToNum(z_3101) - 10D))), ((V)(3D)), ((V)(8D)), cc_3103, Call(cer_36, V.Undef, Lit(ref _sh[409], _ln[409], ((V)(12D)), ((V)(0.7))))), Call(cyl_14, V.Undef, x_3099, ((V)(44D)), ((V)((ToNum(z_3101) - 10D))), ((V)(1.4)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[410], _ln[410], ((V)(8D))))));
}, 1, "", true));
return o_3039;
return default;
}, 1, "build", true), Fn((V _arrowThis3112, int _argc3106, V _a3108, V _a3109, V _a3110, V _a3111, V[] _rest3107) => {
return Lit(ref _sh[411], _ln[411], ((V)(80D)), ((V)(72D)), ((V)("url(#gWarm)")));
}, 0, "glow", true), Fn((V _arrowThis3120, int _argc3113, V c_3119, V _a3116, V _a3117, V _a3118, V[] _rest3114) => {
MC[] _mc3130 = _mc;
return Lit(ref _sh[412], _ln[412], InvokeC(InvokeC(Arr(((V)((-34D))), ((V)(34D))), "map", ref _mc3130[306], Fn((V _arrowThis3129, int _argc3121, V x_3127, V i_3128, V _a3125, V _a3126, V[] _rest3122) => {
return Call(spark_52, V.Undef, c_3119, ((V)((ToNum(x_3127) - 6D))), ((V)(82D)), ((V)((-19D))), ((V)(0.8)), ((V)(((-ToNum(i_3128)) * 0.9))), ((V)("#ffffff")));
}, 2, "", true)), "join", ref _mc3130[307], ((V)(""))));
}, 1, "fx", true));
}, 1, "", true), ref _ic528[106]);
SetC(N_24, "luxBed", Fn((V _arrowThis3138, int _argc3131, V S_3137, V _a3134, V _a3135, V _a3136, V[] _rest3132) => {
return Lit(ref _sh[441], _ln[441], ((V)(140D)), ((V)(156D)), ((V)("sit")), Arr(Lit(ref _sh[414], _ln[414], ((V)((-26D))), ((V)((-10D))), ((V)(44D))), Lit(ref _sh[415], _ln[415], ((V)(26D)), ((V)((-10D))), ((V)(44D)))), Fn((V _arrowThis3146, int _argc3139, V P_3145, V _a3142, V _a3143, V _a3144, V[] _rest3140) => {
MC[] _mc3164 = _mc;
V o_3147 = default;
V EB_3148 = default;
V IV_3149 = default;
double HB_3150 = 0;
double PH_3151 = 0;
o_3147 = Arr();
EB_3148 = ((V)("#2c2420"));
IV_3149 = ((V)("#fffaf1"));
HB_3150 = 76D;
PH_3151 = 150D;
InvokeC(Arr(Arr(((V)((-62D))), ((V)((-72D)))), Arr(((V)(62D)), ((V)((-72D)))), Arr(((V)((-62D))), ((V)(74D))), Arr(((V)(62D)), ((V)(74D)))), "forEach", ref _mc3164[308], Fn((V _arrowThis3163, int _argc3152, V _a3154, V _a3155, V _a3156, V _a3157, V[] _rest3153) => {
V x_3160 = default;
V z_3162 = default;
{ V _t3158 = ListOf(_a3154);
{ V _t3159 = GetIdx(_t3158, 0D);
x_3160 = _t3159; }
{ V _t3161 = GetIdx(_t3158, 1D);
z_3162 = _t3161; }
}
return Call(goldPost_80, V.Undef, o_3147, x_3160, z_3162, ((V)(0D)), ((V)(PH_3151)), ((V)(3D)));
}, 1, "", true));
InvokeC(o_3147, "push", ref _mc3164[309], Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(1D)), ((V)(120D)), ((V)(16D)), ((V)(142D)), EB_3148, Call(wd_35, V.Undef, Lit(ref _sh[416], _ln[416], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(72.4)), ((V)(120D)), ((V)(1.2)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[417], _ln[417], ((V)(0D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(20.6)), ((V)(72.4)), ((V)(120D)), ((V)(1.2)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[418], _ln[418], ((V)(0D)), ((V)(1D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(2D)), ((V)(116D)), ((V)(14D)), ((V)(138D)), IV_3149, Call(fb_37, V.Undef, Lit(ref _sh[419], _ln[419], ((V)(6D))))));
PushC(o_3147, ref _mc3164[310], Call(slab_16, V.Undef, ((V)(0D)), ((V)(22D)), ((V)((-71D))), ((V)(118D)), ((V)(HB_3150)), ((V)(6D)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[420], _ln[420], ((V)(16D)), ((V)(0D))))));
Call(tuftGrid_81, V.Undef, o_3147, ((V)((-52D))), ((V)(52D)), ((V)(40D)), ((V)(92D)), ((V)((-67.6))), ((V)(7D)), ((V)(4D)), VEL_75, GOLD_27);
InvokeC(o_3147, "push", ref _mc3164[311], Call(solid_11, V.Undef, Lit(ref _sh[421], _ln[421], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)(((22D + HB_3150) - 30D)))), ((V)(60D)), ((V)(34D)), ((V)(3D)), ((V)(0.12)), ((V)((PI_31 - 0.12))), ((V)(16D)), Arr(Arr(((V)((-74.6))), ((V)(0D))), Arr(((V)((-67.4))), ((V)(0D)))), GOLD_27, ((V)("metal")))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(((22D + HB_3150) + 3D))), ((V)((-71D))), ((V)(5D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[422], _ln[422], ((V)(0.5)), ((V)(4D))))));
InvokeC(o_3147, "push", ref _mc3164[312], Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(18D)), ((V)(122D)), ((V)(6D)), ((V)(106D)), IVORY_77, Call(fb_37, V.Undef, Lit(ref _sh[423], _ln[423], ((V)(8D)), ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(42D)), ((V)((-30D))), ((V)(122D)), ((V)(2.6)), ((V)(12D)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[424], _ln[424], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(52D)), ((V)(124D)), ((V)(2.4)), ((V)(26D)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[425], _ln[425], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(43.6)), ((V)(39.6)), ((V)(124D)), ((V)(0.8)), ((V)(1.2)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[426], _ln[426], ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3164[315], Fn((V _arrowThis3172, int _argc3165, V sg_3171, V _a3168, V _a3169, V _a3170, V[] _rest3166) => {
MC[] _mc3173 = _mc;
InvokeC(o_3147, "push", ref _mc3173[313], Call(box_12, V.Undef, ((V)((ToNum(sg_3171) * 62.6))), ((V)(24D)), ((V)(52D)), ((V)(1.6)), ((V)(20D)), ((V)(26D)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[427], _ln[427], ((V)(1D))))), Call(box_12, V.Undef, ((V)((ToNum(sg_3171) * 62.8))), ((V)(22.6)), ((V)(52D)), ((V)(1.8)), ((V)(1.6)), ((V)(26.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[428], _ln[428], ((V)(0D)), ((V)(1D))))));
Call(rep_39, V.Undef, ((V)(7D)), Fn((V _arrowThis3181, int _argc3174, V i_3180, V _a3177, V _a3178, V _a3179, V[] _rest3175) => {
MC[] _mc3182 = _mc;
return PushC(o_3147, ref _mc3182[314], Call(box_12, V.Undef, ((V)((ToNum(sg_3171) * 62.8))), ((V)(19.6)), ((V)((41D + (ToNum(i_3180) * 3.6)))), ((V)(0.8)), ((V)(3D)), ((V)(0.8)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[429], _ln[429], ((V)(0D)), ((V)(1D))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3164[317], Fn((V _arrowThis3190, int _argc3183, V sg_3189, V _a3186, V _a3187, V _a3188, V[] _rest3184) => {
MC[] _mc3191 = _mc;
return InvokeC(o_3147, "push", ref _mc3191[316], Call(pillowZ_20, V.Undef, ((V)((ToNum(sg_3189) * 28D))), ((V)(36D)), ((V)((-60D))), ((V)(50D)), ((V)(30D)), ((V)(12D)), IV_3149), Call(throwP_56, V.Undef, ((V)((ToNum(sg_3189) * 18D))), ((V)(36D)), ((V)((-48.4))), ((V)(22D)), (LtN(sg_3189, 0D) ? VEL_75 : ((V)("#1f4f3e")))));
}, 1, "", true));
PushC(o_3147, ref _mc3164[318], Call(solid_11, V.Undef, Lit(ref _sh[430], _ln[430], ((V)("z")), ((V)("rr")), Arr(((V)(0D)), ((V)(44D))), ((V)(16D)), ((V)(8D)), ((V)(7D)), Arr(Arr(((V)((-48.4))), ((V)(3D)), ((V)(0.82))), Arr(((V)((-46.4))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((-44D))), ((V)(0D)), ((V)(1D))), Arr(((V)((-41.6))), ((V)(0.6)), ((V)(0.97))), Arr(((V)((-39.6))), ((V)(3D)), ((V)(0.82)))), GOLD_27, ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3164[320], Fn((V _arrowThis3199, int _argc3192, V sg_3198, V _a3195, V _a3196, V _a3197, V[] _rest3193) => {
MC[] _mc3200 = _mc;
InvokeC(o_3147, "push", ref _mc3200[319], Call(slabX_17, V.Undef, ((V)(0D)), ((V)((PH_3151 - 2D))), ((V)((ToNum(sg_3198) * 73D))), ((V)(128D)), ((V)(4D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[431], _ln[431], ((V)(1D))))), Call(box_12, V.Undef, ((V)((ToNum(sg_3198) * 62D))), ((V)((PH_3151 - 2D))), ((V)(1D)), ((V)(4D)), ((V)(4D)), ((V)(146D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[432], _ln[432], ((V)(1D))))));
return default;
}, 1, "", true));
InvokeC(o_3147, "push", ref _mc3164[321], Call(slab_16, V.Undef, ((V)(0D)), ((V)((PH_3151 - 14D))), ((V)(76D)), ((V)(122D)), ((V)(12D)), ((V)(1.4)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[433], _ln[433], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)((PH_3151 - 15D))), ((V)(76.8)), ((V)(122D)), ((V)(1.4)), ((V)(1D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[434], _ln[434], ((V)(0D)), ((V)(1D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)((PH_3151 - 14D))), ((V)((-76D))), ((V)(122D)), ((V)(12D)), ((V)(1.4)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[435], _ln[435], ((V)(2D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3164[323], Fn((V _arrowThis3208, int _argc3201, V sg_3207, V _a3204, V _a3205, V _a3206, V[] _rest3202) => {
MC[] _mc3209 = _mc;
return InvokeC(o_3147, "push", ref _mc3209[322], Call(slabX_17, V.Undef, ((V)((ToNum(sg_3207) * 64D))), ((V)((PH_3151 - 14D))), ((V)(0D)), ((V)(1.4)), ((V)(12D)), ((V)(146D)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[436], _ln[436], ((V)(2D))))), Call(box_12, V.Undef, ((V)((ToNum(sg_3207) * 64.8))), ((V)((PH_3151 - 15D))), ((V)(0D)), ((V)(1D)), ((V)(1.4)), ((V)(146D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[437], _ln[437], ((V)(0D)), ((V)(1D))))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-56D))), ((V)(74D))), Arr(((V)(56D)), ((V)(74D))), Arr(((V)((-56D))), ((V)((-70D)))), Arr(((V)(56D)), ((V)((-70D))))), "forEach", ref _mc3164[325], Fn((V _arrowThis3222, int _argc3210, V _a3212, V i_3216, V _a3214, V _a3215, V[] _rest3211) => {
MC[] _mc3223 = _mc;
V x_3219 = default;
V z_3221 = default;
{ V _t3217 = ListOf(_a3212);
{ V _t3218 = GetIdx(_t3217, 0D);
x_3219 = _t3218; }
{ V _t3220 = GetIdx(_t3217, 1D);
z_3221 = _t3220; }
}
InvokeC(o_3147, "push", ref _mc3223[324], Call(cyl_14, V.Undef, x_3219, ((V)(16D)), z_3221, ((V)(6D)), ((V)((PH_3151 - 30D))), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[438], _ln[438], ((V)(3.4)), ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.7))), Arr(((V)(40D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(52D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(62D)), ((V)(0D)), ((V)(0.8))), Arr(((V)((PH_3151 - 30D))), ((V)(0D)), ((V)(1.2))))))), Call(ball_15, V.Undef, x_3219, ((V)(66D)), Add(z_3221, ((V)((GtN(z_3221, 0D) ? 3D : 0D)))), ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[439], _ln[439], ((V)(1.6)), ((V)(3D))))));
return default;
}, 2, "", true));
return o_3147;
return default;
}, 1, "build", true), Fn((V _arrowThis3231, int _argc3224, V c_3230, V _a3227, V _a3228, V _a3229, V[] _rest3225) => {
MC[] _mc3240 = _mc;
return Lit(ref _sh[440], _ln[440], InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3239, int _argc3232, V i_3238, V _a3235, V _a3236, V _a3237, V[] _rest3233) => {
return Call(spark_52, V.Undef, c_3230, ((V)(((-40D) + (ToNum(i_3238) * 40D)))), ((V)(148D)), ((V)(76D)), ((V)(0.7)), ((V)(((-ToNum(i_3238)) * 0.6))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _mc3240[326], ((V)(""))));
}, 1, "fx", true));
}, 1, "", true), ref _ic528[107]);
SetC(N_24, "luxDresser", Fn((V _arrowThis3248, int _argc3241, V S_3247, V _a3244, V _a3245, V _a3246, V[] _rest3242) => {
return Lit(ref _sh[462], _ln[462], ((V)(116D)), ((V)(52D)), ((V)(66D)), ((V)(80D)), Fn((V _arrowThis3256, int _argc3249, V P_3255, V _a3252, V _a3253, V _a3254, V[] _rest3250) => {
MC[] _mc3273 = _mc;
V o_3257 = default;
V MIR_3258 = default;
V R_3259 = default;
o_3257 = Arr();
MIR_3258 = ((V)("#d4e2e8"));
R_3259 = Call(rng_50, V.Undef, ((V)("dresser")));
InvokeC(Arr(Arr(((V)((-50D))), ((V)((-18D)))), Arr(((V)(50D)), ((V)((-18D)))), Arr(((V)((-50D))), ((V)(18D))), Arr(((V)(50D)), ((V)(18D)))), "forEach", ref _mc3273[328], Fn((V _arrowThis3271, int _argc3260, V _a3262, V _a3263, V _a3264, V _a3265, V[] _rest3261) => {
MC[] _mc3272 = _mc;
V x_3268 = default;
V z_3270 = default;
{ V _t3266 = ListOf(_a3262);
{ V _t3267 = GetIdx(_t3266, 0D);
x_3268 = _t3267; }
{ V _t3269 = GetIdx(_t3266, 1D);
z_3270 = _t3269; }
}
return PushC(o_3257, ref _mc3272[327], Call(cyl_14, V.Undef, x_3268, ((V)(0D)), z_3270, ((V)(2.6)), ((V)(10D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[442], _ln[442], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(4D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(10D)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true));
InvokeC(o_3257, "push", ref _mc3273[329], Call(box_12, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(108D)), ((V)(52D)), ((V)(44D)), MIR_3258, Call(cer_36, V.Undef, Lit(ref _sh[443], _ln[443], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)), ((V)(112D)), ((V)(4D)), ((V)(48D)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[444], _ln[444], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(61.4)), ((V)(0D)), ((V)(112.8)), ((V)(1D)), ((V)(48.8)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[445], _ln[445], ((V)(2D))))));
Call(veins_79, V.Undef, o_3257, R_3259, ((V)(0D)), ((V)(66.05)), ((V)(0D)), ((V)(100D)), ((V)(40D)), ((V)(5D)));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3281, int _argc3274, V j_3280, V _a3277, V _a3278, V _a3279, V[] _rest3275) => {
return Call(rep_39, V.Undef, ((V)(2D)), Fn((V _arrowThis3289, int _argc3282, V i_3288, V _a3285, V _a3286, V _a3287, V[] _rest3283) => {
MC[] _mc3292 = _mc;
double x_3290 = 0;
double y_3291 = 0;
x_3290 = ((Truthy(i_3288) ? 1D : (-1D)) * 26D);
y_3291 = (14D + (ToNum(j_3280) * 16D));
InvokeC(o_3257, "push", ref _mc3292[330], Call(slab_16, V.Undef, ((V)(x_3290)), ((V)(y_3291)), ((V)(22.4)), ((V)(50D)), ((V)(14D)), ((V)(0.8)), Call(shade_21, V.Undef, MIR_3258, ((V)(1.04))), Call(cer_36, V.Undef, Lit(ref _sh[446], _ln[446], ((V)(1D))))), Call(box_12, V.Undef, ((V)(x_3290)), ((V)((y_3291 + 13.6))), ((V)(22.9)), ((V)(50D)), ((V)(0.6)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[447], _ln[447], ((V)(0D)), ((V)(1D))))), Call(ball_15, V.Undef, ((V)(x_3290)), ((V)((y_3291 + 6.4))), ((V)(23.6)), ((V)(2D)), ((V)("#f4fbff")), Call(cer_36, V.Undef, Lit(ref _sh[448], _ln[448], ((V)(4D)), ((V)(10D)), ((V)(0.92))))), Call(ball_15, V.Undef, ((V)(x_3290)), ((V)((y_3291 + 6.4))), ((V)(23.2)), ((V)(2.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[449], _ln[449], ((V)(0.3)), ((V)(3D)), ((V)(10D))))));
return default;
}, 1, "", true));
}, 1, "", true));
PushC(o_3257, ref _mc3273[331], Call(slab_16, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(22.6)), ((V)(1D)), ((V)(48D)), ((V)(0.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[450], _ln[450], ((V)(0D)), ((V)(1D))))));
InvokeC(o_3257, "push", ref _mc3273[332], Call(solid_11, V.Undef, Lit(ref _sh[451], _ln[451], ((V)("z")), ((V)("el")), Arr(((V)(0D)), ((V)(102D))), ((V)(26D)), ((V)(34D)), ((V)(26D)), Arr(Arr(((V)((-20D))), ((V)(0D))), Arr(((V)((-17.6))), ((V)(0D)))), GOLD_27, ((V)("metal")))), Call(solid_11, V.Undef, Lit(ref _sh[452], _ln[452], ((V)("z")), ((V)("el")), Arr(((V)(0D)), ((V)(102D))), ((V)(22.6)), ((V)(30.6)), ((V)(24D)), Arr(Arr(((V)((-17.6))), ((V)(0D))), Arr(((V)((-17D))), ((V)(0D)))), ((V)("#dbeef5")), ((V)("cer")))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(135D)), ((V)((-19D))), ((V)(4.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[453], _ln[453], ((V)(0.5)), ((V)(4D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(66D)), ((V)((-18.6))), ((V)(14D)), ((V)(4D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[454], _ln[454], ((V)(1D))))));
InvokeC(o_3257, "push", ref _mc3273[333], Call(box_12, V.Undef, ((V)((-34D))), ((V)(66D)), ((V)(2D)), ((V)(20D)), ((V)(9D)), ((V)(14D)), VEL_75, Call(pt_38, V.Undef, Lit(ref _sh[455], _ln[455], ((V)(1.4))))), Call(box_12, V.Undef, ((V)((-34D))), ((V)(75D)), ((V)(2D)), ((V)(21D)), ((V)(1.6)), ((V)(15D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[456], _ln[456], ((V)(1D))))), Call(ball_15, V.Undef, ((V)((-34D))), ((V)(76.6)), ((V)(2D)), ((V)(1.6)), ((V)("#f4fbff")), Call(cer_36, V.Undef, Lit(ref _sh[457], _ln[457], ((V)(3D))))));
InvokeC(Arr(Arr(((V)(26D)), ((V)(4D)), ((V)("#f6a8c4"))), Arr(((V)(36D)), ((V)((-4D))), ((V)("#d8a03a"))), Arr(((V)(34D)), ((V)(10D)), ((V)("#bfe4ff")))), "forEach", ref _mc3273[335], Fn((V _arrowThis3307, int _argc3293, V _a3295, V i_3299, V _a3297, V _a3298, V[] _rest3294) => {
MC[] _mc3308 = _mc;
V x_3302 = default;
V z_3304 = default;
V cc_3306 = default;
{ V _t3300 = ListOf(_a3295);
{ V _t3301 = GetIdx(_t3300, 0D);
x_3302 = _t3301; }
{ V _t3303 = GetIdx(_t3300, 1D);
z_3304 = _t3303; }
{ V _t3305 = GetIdx(_t3300, 2D);
cc_3306 = _t3305; }
}
return InvokeC(o_3257, "push", ref _mc3308[334], Call(cyl_14, V.Undef, x_3302, ((V)(66D)), z_3304, ((V)(3.4)), ((V)((7D + (ToNum(i_3299) * 2D)))), cc_3306, Call(cer_36, V.Undef, Lit(ref _sh[458], _ln[458], ((V)(12D)), ((V)(0.72)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)((7D + (ToNum(i_3299) * 2D)))), ((V)(0D)), ((V)(0.6))))))), Call(ball_15, V.Undef, x_3302, ((V)((73D + (ToNum(i_3299) * 2D)))), z_3304, ((V)(2D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[459], _ln[459], ((V)(3D))))));
}, 2, "", true));
Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis3316, int _argc3309, V i_3315, V _a3312, V _a3313, V _a3314, V[] _rest3310) => {
MC[] _mc3318 = _mc;
double a_3317 = 0;
a_3317 = (PI_31 * (0.15 + (ToNum(i_3315) * 0.05)));
PushC(o_3257, ref _mc3318[336], Call(ball_15, V.Undef, ((V)(((-12D) + (FdLibm.Cos(a_3317) * 10D)))), ((V)(66D)), ((V)((10D + (FdLibm.Sin(a_3317) * 6D)))), ((V)(1.1)), ((V)("#fffaf1")), Call(cer_36, V.Undef, Lit(ref _sh[460], _ln[460], ((V)(3D)), ((V)(6D))))));
return default;
}, 1, "", true));
return o_3257;
return default;
}, 1, "build", true), Fn((V _arrowThis3326, int _argc3319, V c_3325, V _a3322, V _a3323, V _a3324, V[] _rest3320) => {
MC[] _mc3327 = _mc;
return Lit(ref _sh[461], _ln[461], InvokeC(Arr(Call(spark_52, V.Undef, c_3325, ((V)((-8D))), ((V)(112D)), ((V)((-17D))), ((V)(0.9)), ((V)(0D)), ((V)("#ffffff"))), Call(spark_52, V.Undef, c_3325, ((V)(10D)), ((V)(92D)), ((V)((-17D))), ((V)(0.6)), ((V)((-0.8))), ((V)("#ffffff"))), Call(spark_52, V.Undef, c_3325, ((V)(26D)), ((V)(30D)), ((V)(23D)), ((V)(0.6)), ((V)((-1.3))), ((V)("#ffffff")))), "join", ref _mc3327[337], ((V)(""))));
}, 1, "fx", true));
}, 1, "", true), ref _ic528[108]);
SetC(N_24, "luxFountain", Fn((V _arrowThis3335, int _argc3328, V S_3334, V _a3331, V _a3332, V _a3333, V[] _rest3329) => {
return Lit(ref _sh[482], _ln[482], ((V)(124D)), ((V)(100D)), Fn((V _arrowThis3343, int _argc3336, V P_3342, V _a3339, V _a3340, V _a3341, V[] _rest3337) => {
MC[] _mc3347 = _mc;
V o_3344 = default;
V WT_3345 = default;
V swan_3346 = default;
o_3344 = Arr();
WT_3345 = ((V)("#7ec8e3"));
InvokeC(o_3344, "push", ref _mc3347[338], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(51D)), ((V)(13D)), WT_3345, Lit(ref _sh[463], _ln[463], ((V)(39D)), ((V)(32D)), ((V)(0.95)))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(56D)), ((V)(44D)), ((V)(6D)), ((V)(16D)), ((V)(0D)), ((V)((2D * PI_31))), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[464], _ln[464], ((V)(32D))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(0D)), ((V)(57D)), ((V)(45D)), ((V)(8D)), ((V)(1.8)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[465], _ln[465], ((V)(32D))))));
InvokeC(o_3344, "push", ref _mc3347[339], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(13D)), ((V)(0D)), ((V)(9D)), ((V)(24D)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[466], _ln[466], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(18D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(24D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(37D)), ((V)(0D)), ((V)(27D)), ((V)(7D)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[467], _ln[467], ((V)(24D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.35))), Arr(((V)(4D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(7D)), ((V)(0D)), ((V)(1D))))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(27.6)), ((V)(27.6)), ((V)(2.4)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[468], _ln[468], ((V)(24D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(43.2)), ((V)(0D)), ((V)(25D)), ((V)(0.8)), WT_3345, Lit(ref _sh[469], _ln[469], ((V)(22D)), ((V)(0.95)))));
Invoke(o_3344, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(0D)), ((V)(4.6)), ((V)(18D)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[470], _ln[470], ((V)(12D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.2))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)), ((V)(14D)), ((V)(5D)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[471], _ln[471], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.35))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(67D)), ((V)(0D)), ((V)(14.6)), ((V)(14.6)), ((V)(1.8)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[472], _ln[472], ((V)(18D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(66.4)), ((V)(0D)), ((V)(12.6)), ((V)(0.6)), WT_3345, Lit(ref _sh[473], _ln[473], ((V)(16D)), ((V)(0.95)))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(67D)), ((V)(0D)), ((V)(4.2)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[474], _ln[474], ((V)(1.4)), ((V)(5D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(78.4)), ((V)(0D)), ((V)(1.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[475], _ln[475], ((V)(3D))))));
swan_3346 = Fn((V _arrowThis3357, int _argc3348, V x_3354, V z_3355, V d_3356, V _a3353, V[] _rest3349) => {
MC[] _mc3358 = _mc;
InvokeC(o_3344, "push", ref _mc3358[340], Call(ball_15, V.Undef, x_3354, ((V)(11.4)), z_3355, ((V)(7.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[476], _ln[476], ((V)(1.35)), ((V)(0.62)), ((V)(5D)), ((V)(14D))))), Call(ball_15, V.Undef, ((V)((ToNum(x_3354) - (ToNum(d_3356) * 7D)))), ((V)(15.4)), z_3355, ((V)(3.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[477], _ln[477], ((V)(1.2)), ((V)(1.2)), ((V)(3D)), ((V)(10D))))));
InvokeC(Arr(Arr(((V)(3D)), ((V)(17D))), Arr(((V)(4.6)), ((V)(21D))), Arr(((V)(4.4)), ((V)(25D))), Arr(((V)(3.2)), ((V)(28.6)))), "forEach", ref _mc3358[342], Fn((V _arrowThis3371, int _argc3359, V _a3361, V i_3365, V _a3363, V _a3364, V[] _rest3360) => {
MC[] _mc3372 = _mc;
V dx_3368 = default;
V y_3370 = default;
{ V _t3366 = ListOf(_a3361);
{ V _t3367 = GetIdx(_t3366, 0D);
dx_3368 = _t3367; }
{ V _t3369 = GetIdx(_t3366, 1D);
y_3370 = _t3369; }
}
return PushC(o_3344, ref _mc3372[341], Call(ball_15, V.Undef, Add(x_3354, ((V)((ToNum(d_3356) * ToNum(dx_3368))))), y_3370, z_3355, ((V)((1.9 - (ToNum(i_3365) * 0.12)))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[478], _ln[478], ((V)(3D)), ((V)(8D))))));
}, 2, "", true));
InvokeC(o_3344, "push", ref _mc3358[343], Call(ball_15, V.Undef, Add(x_3354, ((V)((ToNum(d_3356) * 1.6)))), ((V)(30.6)), z_3355, ((V)(2.2)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[479], _ln[479], ((V)(3D)), ((V)(8D))))), Call(cyl_14, V.Undef, ((V)((ToNum(x_3354) - (ToNum(d_3356) * 0.4)))), ((V)(30.6)), z_3355, ((V)(0.7)), ((V)(1.8)), ((V)("#2c2420")), Lit(ref _sh[480], _ln[480], ((V)(4D)))));
return default;
}, 3, "", true);
Call(swan_3346, V.Undef, ((V)((-30D))), ((V)(16D)), ((V)(1D)));
Call(swan_3346, V.Undef, ((V)(30D)), ((V)((-14D))), ((V)((-1D))));
Call(swan_3346, V.Undef, ((V)(26D)), ((V)(18D)), ((V)((-1D))));
Call(swan_3346, V.Undef, ((V)((-26D))), ((V)((-16D))), ((V)(1D)));
return o_3344;
return default;
}, 1, "build", true), Fn((V _arrowThis3380, int _argc3373, V c_3379, V _a3376, V _a3377, V _a3378, V[] _rest3374) => {
MC[] _mc3409 = _mc;
IC[] _ic3384 = _ic;
V u_3381 = default;
JsStrBuf f_3382 = null;
V t0_3383 = default;
u_3381 = GetC(c_3379, "k", ref _ic3384[109]);
f_3382 = new JsStrBuf("");
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis3392, int _argc3385, V i_3391, V _a3388, V _a3389, V _a3390, V[] _rest3386) => {
MC[] _mc3396 = _mc;
double a_3393 = 0;
V s_3394 = default;
V e_3395 = default;
a_3393 = (PI_31 * (0.1 + (ToNum(i_3391) * 0.09)));
s_3394 = InvokeC(c_3379, "p", ref _mc3396[344], ((V)((FdLibm.Cos(a_3393) * 27.6))), ((V)(44D)), ((V)((FdLibm.Sin(a_3393) * 27.6))));
e_3395 = InvokeC(c_3379, "p", ref _mc3396[345], ((V)((FdLibm.Cos(a_3393) * 32D))), ((V)(13.4)), ((V)((FdLibm.Sin(a_3393) * 32D))));
f_3382.S("<path d=\"M").V(Call(P2_42, V.Undef, s_3394)).S("Q").V(Call(f1_23, V.Undef, Add(GetI(s_3394, 0), ((V)(((ToNum(GetI(e_3395, 0)) - ToNum(GetI(s_3394, 0))) * 0.9)))))).S(" ").V(Call(f1_23, V.Undef, Add(GetI(s_3394, 1), ((V)((2D * ToNum(u_3381))))))).S(" ").V(Call(P2_42, V.Undef, e_3395)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(u_3381)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(u_3381)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_3381)))))).S("\" opacity=\"0.85\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((10D * ToNum(u_3381)))))).End())), ((V)(0.5)))).S("</path>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis3404, int _argc3397, V i_3403, V _a3400, V _a3401, V _a3402, V[] _rest3398) => {
MC[] _mc3408 = _mc;
double a_3405 = 0;
V s_3406 = default;
V e_3407 = default;
a_3405 = (PI_31 * (0.15 + (ToNum(i_3403) * 0.13)));
s_3406 = InvokeC(c_3379, "p", ref _mc3408[346], ((V)((FdLibm.Cos(a_3405) * 14.6))), ((V)(67D)), ((V)((FdLibm.Sin(a_3405) * 14.6))));
e_3407 = InvokeC(c_3379, "p", ref _mc3408[347], ((V)((FdLibm.Cos(a_3405) * 24D))), ((V)(44D)), ((V)((FdLibm.Sin(a_3405) * 24D))));
f_3382.S("<path d=\"M").V(Call(P2_42, V.Undef, s_3406)).S("Q").V(Call(f1_23, V.Undef, Add(GetI(s_3406, 0), ((V)(((ToNum(GetI(e_3407, 0)) - ToNum(GetI(s_3406, 0))) * 0.9)))))).S(" ").V(Call(f1_23, V.Undef, GetI(s_3406, 1))).S(" ").V(Call(P2_42, V.Undef, e_3407)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_3381)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_3381)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_3381)))))).S("\" opacity=\"0.85\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((8D * ToNum(u_3381)))))).End())), ((V)(0.45)))).S("</path>");
return default;
}, 1, "", true));
t0_3383 = InvokeC(c_3379, "p", ref _mc3409[348], ((V)(0D)), ((V)(80D)), ((V)(0D)));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3417, int _argc3410, V i_3416, V _a3413, V _a3414, V _a3415, V[] _rest3411) => {
MC[] _mc3419 = _mc;
V e_3418 = default;
e_3418 = InvokeC(c_3379, "p", ref _mc3419[349], ((V)((FdLibm.Cos((ToNum(i_3416) * 1.26)) * 10D))), ((V)(67D)), ((V)((FdLibm.Sin((ToNum(i_3416) * 1.26)) * 10D))));
f_3382.S("<path d=\"M").V(Call(P2_42, V.Undef, t0_3383)).S("Q").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(t0_3383, 0), GetI(e_3418, 0))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(t0_3383, 1)) - (10D * ToNum(u_3381))))))).S(" ").V(Call(P2_42, V.Undef, e_3418)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(u_3381)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_3381)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_3381)))))).S("\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((7D * ToNum(u_3381)))))).End())), ((V)(0.5)))).S("</path>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-30D))), ((V)(16D)), ((V)(1D))), Arr(((V)(30D)), ((V)((-14D))), ((V)((-1D)))), Arr(((V)(26D)), ((V)(18D)), ((V)((-1D)))), Arr(((V)((-26D))), ((V)((-16D))), ((V)(1D)))), "forEach", ref _mc3409[352], Fn((V _arrowThis3434, int _argc3420, V _a3422, V i_3426, V _a3424, V _a3425, V[] _rest3421) => {
MC[] _mc3437 = _mc;
V s_3435 = default;
V e_3436 = default;
V x_3429 = default;
V z_3431 = default;
V d_3433 = default;
{ V _t3427 = ListOf(_a3422);
{ V _t3428 = GetIdx(_t3427, 0D);
x_3429 = _t3428; }
{ V _t3430 = GetIdx(_t3427, 1D);
z_3431 = _t3430; }
{ V _t3432 = GetIdx(_t3427, 2D);
d_3433 = _t3432; }
}
s_3435 = InvokeC(c_3379, "p", ref _mc3437[350], Add(x_3429, ((V)((ToNum(d_3433) * 3D)))), ((V)(30.6)), z_3431);
e_3436 = InvokeC(c_3379, "p", ref _mc3437[351], Add(x_3429, ((V)((ToNum(d_3433) * 16D)))), ((V)(13.4)), z_3431);
f_3382.S("<path d=\"M").V(Call(P2_42, V.Undef, s_3435)).S("Q").V(Call(f1_23, V.Undef, Add(GetI(s_3435, 0), ((V)(((ToNum(GetI(e_3436, 0)) - ToNum(GetI(s_3435, 0))) * 0.5)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(s_3435, 1)) - (6D * ToNum(u_3381))))))).S(" ").V(Call(P2_42, V.Undef, e_3436)).S("\" fill=\"none\" stroke=\"#e6f6ff\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((0.8 * ToNum(u_3381)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((2D * ToNum(u_3381)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((1.4 * ToNum(u_3381)))))).S("\">").V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((6.8 * ToNum(u_3381)))))).End())), ((V)(0.5)), ((V)(((-ToNum(i_3426)) * 0.1))))).S("</path>");
return default;
}, 2, "", true));
f_3382.S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3379, "p", ref _ic3384[110]), ((V)(13.2)))).S("\">").V(InvokeC(Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis3445, int _argc3438, V i_3444, V _a3441, V _a3442, V _a3443, V[] _rest3439) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(GetK(Arr(((V)((-34D))), ((V)(34D)), ((V)(0D)), ((V)(10D))), i_3444)).S("\" cy=\"").V(GetK(Arr(((V)(10D)), ((V)((-6D))), ((V)(30D)), ((V)((-30D)))), i_3444)).S("\" rx=\"2\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\">").V(Call(an_40, V.Undef, ((V)("rx")), ((V)("2;12")), ((V)(2.2)), ((V)(((-ToNum(i_3444)) * 0.55))))).V(Call(an_40, V.Undef, ((V)("ry")), ((V)("2;12")), ((V)(2.2)), ((V)(((-ToNum(i_3444)) * 0.55))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.9;0")), ((V)(2.2)), ((V)(((-ToNum(i_3444)) * 0.55))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc3409[353], ((V)("")))).S("</g>");
f_3382.V(InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3453, int _argc3446, V i_3452, V _a3449, V _a3450, V _a3451, V[] _rest3447) => {
return Call(spark_52, V.Undef, c_3379, GetK(Arr(((V)((-30D))), ((V)(30D)), ((V)(0D))), i_3452), GetK(Arr(((V)(28D)), ((V)(28D)), ((V)(76D))), i_3452), GetK(Arr(((V)(16D)), ((V)((-14D))), ((V)(0D))), i_3452), ((V)(0.6)), ((V)(((-ToNum(i_3452)) * 0.6))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _mc3409[354], ((V)(""))));
return Lit(ref _sh[481], _ln[481], ((V)(f_3382.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic528[111]);
SetC(N_24, "luxDaybed", Fn((V _arrowThis3461, int _argc3454, V S_3460, V _a3457, V _a3458, V _a3459, V[] _rest3455) => {
return Lit(ref _sh[500], _ln[500], ((V)(132D)), ((V)(112D)), ((V)("sit")), Arr(Lit(ref _sh[483], _ln[483], ((V)((-24D))), ((V)(8D)), ((V)(26D))), Lit(ref _sh[484], _ln[484], ((V)(24D)), ((V)(8D)), ((V)(26D)))), Fn((V _arrowThis3469, int _argc3462, V P_3468, V _a3465, V _a3466, V _a3467, V[] _rest3463) => {
MC[] _mc3474 = _mc;
V o_3470 = default;
double PH_3471 = 0;
V SILK_3472 = default;
double hp_3473 = 0;
o_3470 = Arr();
PH_3471 = 124D;
SILK_3472 = ((V)("#f8f3ea"));
hp_3473 = (PH_3471 - 11.2);
InvokeC(o_3470, "push", ref _mc3474[355], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(126D)), ((V)(10D)), ((V)(106D)), MARB_78, Call(cer_36, V.Undef, Lit(ref _sh[485], _ln[485], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(127D)), ((V)(1.2)), ((V)(107D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[486], _ln[486], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(11.2)), ((V)(0D)), ((V)(106D)), ((V)(12D)), ((V)(84D)), SILK_3472, Call(fb_37, V.Undef, Lit(ref _sh[487], _ln[487], ((V)(8D))))));
InvokeC(Arr(Arr(((V)((-58D))), ((V)((-45D)))), Arr(((V)(58D)), ((V)((-45D)))), Arr(((V)((-58D))), ((V)(45D))), Arr(((V)(58D)), ((V)(45D)))), "forEach", ref _mc3474[357], Fn((V _arrowThis3486, int _argc3475, V _a3477, V _a3478, V _a3479, V _a3480, V[] _rest3476) => {
MC[] _mc3487 = _mc;
V x_3483 = default;
V z_3485 = default;
{ V _t3481 = ListOf(_a3477);
{ V _t3482 = GetIdx(_t3481, 0D);
x_3483 = _t3482; }
{ V _t3484 = GetIdx(_t3481, 1D);
z_3485 = _t3484; }
}
return PushC(o_3470, ref _mc3487[356], Call(cyl_14, V.Undef, x_3483, ((V)(11.2)), z_3485, ((V)(2.4)), ((V)(hp_3473)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[488], _ln[488], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.5))), Arr(((V)((hp_3473 * 0.06))), ((V)(0D)), ((V)(1.1))), Arr(((V)((hp_3473 * 0.12))), ((V)(0D)), ((V)(1.5))), Arr(((V)((hp_3473 * 0.16))), ((V)(0D)), ((V)(0.9))), Arr(((V)((hp_3473 * 0.84))), ((V)(0D)), ((V)(0.9))), Arr(((V)((hp_3473 * 0.9))), ((V)(0D)), ((V)(1.4))), Arr(((V)(hp_3473)), ((V)(0D)), ((V)(1D))))))));
}, 1, "", true));
PushC(o_3470, ref _mc3474[358], Call(solid_11, V.Undef, Lit(ref _sh[489], _ln[489], ((V)("x")), ((V)("el")), Arr(((V)((-34D))), ((V)(31.2))), ((V)(8D)), ((V)(8D)), ((V)(14D)), Arr(Arr(((V)((-52D))), ((V)(0D)), ((V)(0.75))), Arr(((V)((-50D))), ((V)(0D)), ((V)(1D))), Arr(((V)(50D)), ((V)(0D)), ((V)(1D))), Arr(((V)(52D)), ((V)(0D)), ((V)(0.75)))), ((V)("#1f4f3e")), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(Arr(((V)((-34D))), ((V)("#e9c66a"))), Arr(((V)((-12D))), IVORY_77), Arr(((V)(12D)), ((V)("#1f4f3e"))), Arr(((V)(34D)), ((V)("#e9c66a")))), "forEach", ref _mc3474[360], Fn((V _arrowThis3499, int _argc3488, V _a3490, V _a3491, V _a3492, V _a3493, V[] _rest3489) => {
MC[] _mc3500 = _mc;
V x_3496 = default;
V cc_3498 = default;
{ V _t3494 = ListOf(_a3490);
{ V _t3495 = GetIdx(_t3494, 0D);
x_3496 = _t3495; }
{ V _t3497 = GetIdx(_t3494, 1D);
cc_3498 = _t3497; }
}
return PushC(o_3470, ref _mc3500[359], Call(throwP_56, V.Undef, x_3496, ((V)(23.2)), ((V)((-21.5))), ((V)(22D)), cc_3498));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3474[362], Fn((V _arrowThis3508, int _argc3501, V sg_3507, V _a3504, V _a3505, V _a3506, V[] _rest3502) => {
MC[] _mc3509 = _mc;
InvokeC(o_3470, "push", ref _mc3509[361], Call(slabX_17, V.Undef, ((V)(0D)), ((V)(PH_3471)), ((V)((ToNum(sg_3507) * 48D))), ((V)(120D)), ((V)(3D)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[490], _ln[490], ((V)(1D))))), Call(box_12, V.Undef, ((V)((ToNum(sg_3507) * 58D))), ((V)(PH_3471)), ((V)(0D)), ((V)(3D)), ((V)(3D)), ((V)(98D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[491], _ln[491], ((V)(1D))))));
return default;
}, 1, "", true));
InvokeC(o_3470, "push", ref _mc3474[363], Call(solid_11, V.Undef, Lit(ref _sh[492], _ln[492], ((V)("y")), ((V)("rr")), Arr(((V)(0D)), ((V)(0D))), ((V)(64D)), ((V)(54D)), ((V)(10D)), Arr(Arr(((V)((PH_3471 + 3D))), ((V)(0D)), ((V)(1D))), Arr(((V)((PH_3471 + 7D))), ((V)(0D)), ((V)(0.92))), Arr(((V)((PH_3471 + 20D))), ((V)(0D)), ((V)(0.42))), Arr(((V)((PH_3471 + 25D))), ((V)(0D)), ((V)(0.12)))), SILK_3472, ((V)(1D)), ((V)("fab")))), Call(ball_15, V.Undef, ((V)(0D)), ((V)((PH_3471 + 24D))), ((V)(0D)), ((V)(4D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[493], _ln[493], ((V)(4D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((PH_3471 + 31D))), ((V)(0D)), ((V)(0.8)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[494], _ln[494], ((V)(4D))))));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3517, int _argc3510, V i_3516, V _a3513, V _a3514, V _a3515, V[] _rest3511) => {
MC[] _mc3519 = _mc;
double x_3518 = 0;
x_3518 = ((-48D) + (ToNum(i_3516) * 24D));
PushC(o_3470, ref _mc3519[364], Call(slab_16, V.Undef, ((V)(x_3518)), ((V)((PH_3471 - 8D))), ((V)(54.6)), ((V)(22D)), ((V)(10.8)), ((V)(1D)), SILK_3472, Call(fb_37, V.Undef, Lit(ref _sh[495], _ln[495], ((V)(6D))))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3474[366], Fn((V _arrowThis3527, int _argc3520, V sg_3526, V _a3523, V _a3524, V _a3525, V[] _rest3521) => {
return Call(rep_39, V.Undef, ((V)(4D)), Fn((V _arrowThis3535, int _argc3528, V i_3534, V _a3531, V _a3532, V _a3533, V[] _rest3529) => {
MC[] _mc3536 = _mc;
return PushC(o_3470, ref _mc3536[365], Call(slabX_17, V.Undef, ((V)((ToNum(sg_3526) * 64.6))), ((V)((PH_3471 - 8D))), ((V)(((-36D) + (ToNum(i_3534) * 24D)))), ((V)(1D)), ((V)(10.8)), ((V)(22D)), SILK_3472, Call(fb_37, V.Undef, Lit(ref _sh[496], _ln[496], ((V)(6D))))));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-59.5))), ((V)(51.7))), Arr(((V)(59.5)), ((V)(51.7))), Arr(((V)((-59.5))), ((V)((-51.7)))), Arr(((V)(59.5)), ((V)((-51.7))))), "forEach", ref _mc3474[368], Fn((V _arrowThis3548, int _argc3537, V _a3539, V _a3540, V _a3541, V _a3542, V[] _rest3538) => {
MC[] _mc3552 = _mc;
IC[] _ic3551 = _ic;
V C_3549 = default;
V T_3550 = default;
V x_3545 = default;
V z_3547 = default;
{ V _t3543 = ListOf(_a3539);
{ V _t3544 = GetIdx(_t3543, 0D);
x_3545 = _t3544; }
{ V _t3546 = GetIdx(_t3543, 1D);
z_3547 = _t3546; }
}
C_3549 = Call(cyl_14, V.Undef, x_3545, ((V)(11.2)), z_3547, ((V)(5D)), ((V)((PH_3471 - 19.2))), SILK_3472, Call(fb_37, V.Undef, Lit(ref _sh[497], _ln[497], ((V)(2.2)), ((V)(12D)), ((V)(0.82)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.3))), Arr(((V)(37D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(47D)), ((V)(0D)), ((V)(0.45))), Arr(((V)(57D)), ((V)(0D)), ((V)(0.8))), Arr(((V)((PH_3471 - 19.2))), ((V)(0D)), ((V)(1.4)))))));
T_3550 = Call(ball_15, V.Undef, x_3545, ((V)(54.6)), z_3547, ((V)(2.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[498], _ln[498], ((V)(1.5)), ((V)(0.6)), ((V)(3D)))));
SetC(T_3550, "par", C_3549, ref _ic3551[112]);
InvokeC(o_3470, "push", ref _mc3552[367], C_3549, T_3550);
return default;
}, 1, "", true));
return o_3470;
return default;
}, 1, "build", true), Fn((V _arrowThis3560, int _argc3553, V c_3559, V _a3556, V _a3557, V _a3558, V[] _rest3554) => {
MC[] _mc3569 = _mc;
return Lit(ref _sh[499], _ln[499], InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3568, int _argc3561, V i_3567, V _a3564, V _a3565, V _a3566, V[] _rest3562) => {
return Call(spark_52, V.Undef, c_3559, ((V)(((-40D) + (ToNum(i_3567) * 40D)))), ((V)(128D)), ((V)(50D)), ((V)(0.6)), ((V)(((-ToNum(i_3567)) * 0.7))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _mc3569[369], ((V)(""))));
}, 1, "fx", true));
}, 1, "", true), ref _ic528[113]);
SetC(N_24, "luxBooth", Fn((V _arrowThis3577, int _argc3570, V S_3576, V _a3573, V _a3574, V _a3575, V[] _rest3571) => {
MC[] _mc3631 = _mc;
double R0_3578 = 0;
double Rz_3579 = 0;
double a0_3580 = 0;
double a1_3581 = 0;
double zc_3582 = 0;
double n_3583 = 0;
V segs_3584 = default;
V PL_3585 = default;
V LB1_3586 = default;
V LB2_3587 = default;
R0_3578 = 84D;
Rz_3579 = 62D;
a0_3580 = (PI_31 * 1.04);
a1_3581 = (PI_31 * 1.96);
zc_3582 = 20D;
n_3583 = 4D;
segs_3584 = Call(rep_39, V.Undef, ((V)(n_3583)), FnTup((V _arrowThis3595, int _argc3588, V i_3594, V _a3591, V _a3592, V _a3593, V[] _rest3589) => {
return new Tup(((V)((a0_3580 + (((a1_3581 - a0_3580) * ToNum(i_3594)) / n_3583)))), ((V)((a0_3580 + (((a1_3581 - a0_3580) * ToNum(Add(i_3594, ((V)(1D))))) / n_3583)))));
}, 1, "", true));
PL_3585 = ((V)("#5a2a5e"));
LB1_3586 = FnTup((V _arrowThis3603, int _argc3596, V P_3602, V _a3599, V _a3600, V _a3601, V[] _rest3597) => {
return new Tup(Call(arcW_18, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(zc_3582)), ((V)(R0_3578)), ((V)(Rz_3579)), ((V)(46D)), ((V)(3D)), ((V)(a0_3580)), ((V)(a1_3581)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[501], _ln[501], ((V)(20D))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(zc_3582)), ((V)(R0_3578)), ((V)(Rz_3579)), ((V)(12D)), ((V)(62D)), ((V)(a0_3580)), ((V)(a1_3581)), PL_3585, Call(fb_37, V.Undef, Lit(ref _sh[502], _ln[502], ((V)(20D))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(65D)), ((V)(zc_3582)), ((V)((R0_3578 + 0.6))), ((V)((Rz_3579 + 0.6))), ((V)(13.2)), ((V)(2D)), ((V)(a0_3580)), ((V)(a1_3581)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[503], _ln[503], ((V)(20D))))));
}, 1, "", true);
LB2_3587 = Fn((V _arrowThis3611, int _argc3604, V P_3610, V _a3607, V _a3608, V _a3609, V[] _rest3605) => {
return Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis3619, int _argc3612, V i_3618, V _a3615, V _a3616, V _a3617, V[] _rest3613) => {
double s0_3620 = 0;
double s1_3621 = 0;
s0_3620 = ((a0_3580 + (((a1_3581 - a0_3580) * ToNum(i_3618)) / 12D)) + 0.008);
s1_3621 = ((a0_3580 + (((a1_3581 - a0_3580) * ToNum(Add(i_3618, ((V)(1D))))) / 12D)) - 0.008);
return Call(arcW_18, V.Undef, ((V)(0D)), ((V)(19D)), ((V)(zc_3582)), ((V)((R0_3578 - 12D))), ((V)((Rz_3579 - 12D))), ((V)(6D)), ((V)(42D)), ((V)(s0_3620)), ((V)(s1_3621)), Call(shade_21, V.Undef, PL_3585, ((V)(1.16))), Call(fb_37, V.Undef, Lit(ref _sh[504], _ln[504], ((V)(2D)))));
return default;
}, 1, "", true));
}, 1, "", true);
return Lit(ref _sh[522], _ln[522], ((V)(((R0_3578 * 2D) + 8D))), ((V)(((Rz_3579 * 2D) + 10D))), ((V)("sit")), Arr(Lit(ref _sh[505], _ln[505], ((V)(1D)), LB1_3586), Lit(ref _sh[506], _ln[506], ((V)(1D)), LB2_3587)), InvokeC(segs_3584, "map", ref _mc3631[370], Fn((V _arrowThis3629, int _argc3622, V s_3628, V _a3625, V _a3626, V _a3627, V[] _rest3623) => {
double m_3630 = 0;
m_3630 = (ToNum(Add(GetI(s_3628, 0), GetI(s_3628, 1))) / 2D);
return Lit(ref _sh[507], _ln[507], ((V)((FdLibm.Cos(m_3630) * 50D))), ((V)((zc_3582 + (FdLibm.Sin(m_3630) * 37D)))), ((V)(28D)));
return default;
}, 1, "", true)), Fn((V _arrowThis3639, int _argc3632, V P_3638, V _a3635, V _a3636, V _a3637, V[] _rest3633) => {
MC[] _mc3645 = _mc;
IC[] _ic3659 = _ic;
V o_3640 = default;
V TT_3641 = default;
V RIM_3642 = default;
V coupe_3643 = default;
V BK_3644 = default;
o_3640 = Arr();
PushC(o_3640, ref _mc3645[371], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(zc_3582)), ((V)((R0_3578 - 12D))), ((V)((Rz_3579 - 12D))), ((V)(34D)), ((V)(16D)), ((V)(a0_3580)), ((V)(a1_3581)), Call(shade_21, V.Undef, PL_3585, ((V)(0.85))), Call(fb_37, V.Undef, Lit(ref _sh[508], _ln[508], ((V)(20D))))));
InvokeC(segs_3584, "forEach", ref _mc3645[373], Fn((V _arrowThis3657, int _argc3646, V _a3648, V _a3649, V _a3650, V _a3651, V[] _rest3647) => {
MC[] _mc3658 = _mc;
V s0_3654 = default;
V s1_3656 = default;
{ V _t3652 = ListOf(_a3648);
{ V _t3653 = GetIdx(_t3652, 0D);
s0_3654 = _t3653; }
{ V _t3655 = GetIdx(_t3652, 1D);
s1_3656 = _t3655; }
}
return PushC(o_3640, ref _mc3658[372], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(19D)), ((V)(zc_3582)), ((V)((R0_3578 - 18D))), ((V)((Rz_3579 - 18D))), ((V)(28D)), ((V)(8D)), Add(s0_3654, ((V)(0.01))), ((V)((ToNum(s1_3656) - 0.01))), Call(shade_21, V.Undef, PL_3585, ((V)(1.1))), Call(fb_37, V.Undef, Lit(ref _sh[509], _ln[509], ((V)(4D))))));
}, 1, "", true));
TT_3641 = Call(cyl_14, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((zc_3582 + 8D))), ((V)(24D)), ((V)(3D)), ((V)("#1a181e")), Call(cer_36, V.Undef, Lit(ref _sh[510], _ln[510], ((V)(26D)))));
RIM_3642 = Call(arcW_18, V.Undef, ((V)(0D)), ((V)(28D)), ((V)((zc_3582 + 8D))), ((V)(24.6)), ((V)(24.6)), ((V)(1.2)), ((V)(3D)), ((V)(0D)), ((V)((2D * PI_31))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[511], _ln[511], ((V)(26D)))));
SetC(RIM_3642, "par", TT_3641, ref _ic3659[114]);
InvokeC(o_3640, "push", ref _mc3645[374], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((zc_3582 + 8D))), ((V)(12D)), ((V)(2D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[512], _ln[512], ((V)(18D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((zc_3582 + 8D))), ((V)(3D)), ((V)(26D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[513], _ln[513], ((V)(10D))))), TT_3641, RIM_3642);
coupe_3643 = Fn((V _arrowThis3669, int _argc3660, V x_3666, V y_3667, V z_3668, V _a3665, V[] _rest3661) => {
MC[] _mc3670 = _mc;
InvokeC(o_3640, "push", ref _mc3670[375], Call(cyl_14, V.Undef, x_3666, y_3667, z_3668, ((V)(1.6)), ((V)(0.6)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[514], _ln[514], ((V)(8D)), ((V)(0.6))))), Call(cyl_14, V.Undef, x_3666, Add(y_3667, ((V)(0.6))), z_3668, ((V)(0.4)), ((V)(3D)), GL_30, Call(cer_36, V.Undef, Lit(ref _sh[515], _ln[515], ((V)(4D)), ((V)(0.6))))), Call(cyl_14, V.Undef, x_3666, Add(y_3667, ((V)(3.6))), z_3668, ((V)(3.4)), ((V)(2.2)), ((V)("#f2d27a")), Lit(ref _sh[516], _ln[516], ((V)(12D)), ((V)(0.7)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.3))), Arr(((V)(2.2)), ((V)(0D)), ((V)(1D)))))));
return default;
}, 3, "", true);
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis3678, int _argc3671, V i_3677, V _a3674, V _a3675, V _a3676, V[] _rest3672) => {
double a_3679 = 0;
a_3679 = (((ToNum(i_3677) / 6D) * 2D) * PI_31);
Call(coupe_3643, V.Undef, ((V)((FdLibm.Cos(a_3679) * 9D))), ((V)(31D)), ((V)(((zc_3582 + 8D) + (FdLibm.Sin(a_3679) * 9D)))));
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3687, int _argc3680, V i_3686, V _a3683, V _a3684, V _a3685, V[] _rest3681) => {
double a_3688 = 0;
a_3688 = ((((ToNum(i_3686) / 3D) * 2D) * PI_31) + 0.5);
Call(coupe_3643, V.Undef, ((V)((FdLibm.Cos(a_3688) * 5.2))), ((V)(36.8)), ((V)(((zc_3582 + 8D) + (FdLibm.Sin(a_3688) * 5.2)))));
return default;
}, 1, "", true));
Call(coupe_3643, V.Undef, ((V)(0D)), ((V)(42.6)), ((V)((zc_3582 + 8D))));
BK_3644 = Call(cyl_14, V.Undef, ((V)(16D)), ((V)(31D)), ((V)((zc_3582 - 2D))), ((V)(5D)), ((V)(9D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[517], _ln[517], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(1D)))))));
InvokeC(o_3640, "push", ref _mc3645[376], BK_3644, Call(cyl_14, V.Undef, ((V)(16D)), ((V)(40D)), ((V)((zc_3582 - 2D))), ((V)(2.4)), ((V)(7.4)), ((V)("#1f3a2a")), Lit(ref _sh[518], _ln[518], ((V)(10D)))), Call(cyl_14, V.Undef, ((V)(16D)), ((V)(47.4)), ((V)((zc_3582 - 2D))), ((V)(1D)), ((V)(5D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[519], _ln[519], ((V)(6D))))));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3696, int _argc3689, V i_3695, V _a3692, V _a3693, V _a3694, V[] _rest3690) => {
MC[] _mc3699 = _mc;
IC[] _ic3698 = _ic;
V c_3697 = default;
c_3697 = Call(ball_15, V.Undef, ((V)((13.4 + ((ToNum(i_3695) % 3D) * 2.6)))), ((V)(39.4)), ((V)(((zc_3582 - 4D) + ((ToNum(i_3695) % 2D) * 4D)))), ((V)(1.4)), ((V)("#e8f6ff")), Call(cer_36, V.Undef, Lit(ref _sh[520], _ln[520], ((V)(2D)), ((V)(6D)), ((V)(0.8)))));
SetC(c_3697, "par", BK_3644, ref _ic3698[115]);
SetC(c_3697, "fn", Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ref _ic3698[116]);
PushC(o_3640, ref _mc3699[377], c_3697);
return default;
}, 1, "", true));
return o_3640;
return default;
}, 1, "build", true), Fn((V _arrowThis3707, int _argc3700, V c_3706, V _a3703, V _a3704, V _a3705, V[] _rest3701) => {
MC[] _mc3730 = _mc;
IC[] _ic3731 = _ic;
JsStrBuf f_3708 = null;
JsStrBuf under_3709 = null;
f_3708 = new JsStrBuf("");
under_3709 = JsStrBuf.Local("");
Call(rep_39, V.Undef, ((V)(9D)), Fn((V _arrowThis3717, int _argc3710, V i_3716, V _a3713, V _a3714, V _a3715, V[] _rest3711) => {
MC[] _mc3720 = _mc;
IC[] _ic3721 = _ic;
V a_3718 = default;
V d_3719 = default;
a_3718 = InvokeC(c_3706, "p", ref _mc3720[378], ((V)((((ToNum(i_3716) % 3D) - 1D) * 4D))), ((V)((34D + (System.Math.Floor((ToNum(i_3716) / 3D)) * 5D)))), ((V)(((zc_3582 + 8D) + (NumTruthy((ToNum(i_3716) % 2D)) ? 2D : (-2D))))));
d_3719 = InvokeC(((V)((1.4 + ((ToNum(i_3716) % 3D) * 0.3)))), "toFixed", ref _mc3720[379], ((V)(1D)));
f_3708.S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(a_3718, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(a_3718, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.5 * ToNum(GetC(c_3706, "k", ref _ic3721[117]))))))).S("\" fill=\"#fffbe0\">").V(Call(an_40, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_3718, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_3718, 1)) - (8D * ToNum(GetC(c_3706, "k", ref _ic3721[118])))))))).End())), d_3719, ((V)(((-ToNum(i_3716)) * 0.21))))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_3719, ((V)(((-ToNum(i_3716)) * 0.21))))).S("</circle>");
return default;
}, 1, "", true));
f_3708.V(InvokeC(Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3729, int _argc3722, V i_3728, V _a3725, V _a3726, V _a3727, V[] _rest3723) => {
return Call(spark_52, V.Undef, c_3706, ((V)(((ToNum(i_3728) - 1D) * 6D))), ((V)(46D)), ((V)((zc_3582 + 8D))), ((V)(0.7)), ((V)(((-ToNum(i_3728)) * 0.5))), ((V)("#fff1c4")));
}, 1, "", true)), "join", ref _mc3730[380], ((V)(""))));
under_3709.Set(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3706, "p", ref _ic3731[119]), ((V)(0.3)))).S(" translate(0 ").N(zc_3582).S(")\"><ellipse rx=\"").N((R0_3578 + 8D)).S("\" ry=\"").N((Rz_3579 + 8D)).S("\" fill=\"#b48cff\" opacity=\"0.25\">").V(Call(an_40, V.Undef, ((V)("fill")), ((V)("#b48cff;#ff6ad5;#6ac8ff;#b48cff")), ((V)(4D)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.15;0.35;0.15")), ((V)(1.4)))).S("</ellipse></g>").End());
return Lit(ref _sh[521], _ln[521], ((V)(under_3709.Str)), ((V)(f_3708.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic528[120]);
SetC(N_24, "luxDJ", Fn((V _arrowThis3739, int _argc3732, V S_3738, V _a3735, V _a3736, V _a3737, V[] _rest3733) => {
return Lit(ref _sh[548], _ln[548], ((V)(160D)), ((V)(96D)), Arr(((V)(0D)), ((V)(10D)), ((V)(0D)), ((V)(0D))), Fn((V _arrowThis3747, int _argc3740, V P_3746, V _a3743, V _a3744, V _a3745, V[] _rest3741) => {
MC[] _mc3750 = _mc;
V o_3748 = default;
V BK_3749 = default;
o_3748 = Arr();
BK_3749 = ((V)("#16161b"));
InvokeC(o_3748, "push", ref _mc3750[381], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(156D)), ((V)(10D)), ((V)(90D)), BK_3749, Call(mt_34, V.Undef, Lit(ref _sh[523], _ln[523], ((V)(2D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(9.4)), ((V)(0D)), ((V)(157D)), ((V)(1.2)), ((V)(91D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[524], _ln[524], ((V)(2D))))));
PushC(o_3748, ref _mc3750[382], Call(box_12, V.Undef, ((V)(0D)), ((V)(10.6)), ((V)(14D)), ((V)(132D)), ((V)(46D)), ((V)(30D)), ((V)("#1d1d22")), Call(mt_34, V.Undef, Lit(ref _sh[525], _ln[525], ((V)(2D))))));
Call(rep_39, V.Undef, ((V)(5D)), Fn((V _arrowThis3758, int _argc3751, V j_3757, V _a3754, V _a3755, V _a3756, V[] _rest3752) => {
return Call(rep_39, V.Undef, ((V)(14D)), Fn((V _arrowThis3766, int _argc3759, V i_3765, V _a3762, V _a3763, V _a3764, V[] _rest3760) => {
MC[] _mc3767 = _mc;
return PushC(o_3748, ref _mc3767[383], Call(slab_16, V.Undef, ((V)(((-61D) + (ToNum(i_3765) * 9.4)))), ((V)((13D + (ToNum(j_3757) * 8.6)))), ((V)(29.4)), ((V)(8.6)), ((V)(7.8)), ((V)(0.6)), ((V)((NumTruthy((ToNum(Add(i_3765, j_3757)) % 3D)) ? "#cfd6e0" : "#e8eef4"))), Call(mt_34, V.Undef, Lit(ref _sh[526], _ln[526], ((V)(0.4))))));
}, 1, "", true));
}, 1, "", true));
PushC(o_3748, ref _mc3750[384], Call(box_12, V.Undef, ((V)(0D)), ((V)(56.6)), ((V)(14D)), ((V)(138D)), ((V)(3D)), ((V)(34D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[527], _ln[527], ((V)(1D))))));
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _mc3750[386], Fn((V _arrowThis3775, int _argc3768, V x_3774, V _a3771, V _a3772, V _a3773, V[] _rest3769) => {
MC[] _mc3776 = _mc;
InvokeC(o_3748, "push", ref _mc3776[385], Call(box_12, V.Undef, x_3774, ((V)(59.6)), ((V)(14D)), ((V)(34D)), ((V)(4D)), ((V)(28D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, Lit(ref _sh[528], _ln[528], ((V)(2D))))), Call(cyl_14, V.Undef, ((V)((ToNum(x_3774) - 2D))), ((V)(63.6)), ((V)(15D)), ((V)(11D)), ((V)(1.2)), ((V)("#111114")), Lit(ref _sh[529], _ln[529], ((V)(22D)))), Call(cyl_14, V.Undef, ((V)((ToNum(x_3774) - 2D))), ((V)(64.8)), ((V)(15D)), ((V)(3D)), ((V)(0.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[530], _ln[530], ((V)(12D))))), Call(box_12, V.Undef, Add(x_3774, ((V)(12D))), ((V)(63.6)), ((V)(6D)), ((V)(1.4)), ((V)(1.4)), ((V)(14D)), CH_28, Call(mt_34, V.Undef, Lit(ref _sh[531], _ln[531], ((V)(0.6)), ((V)(0.4))))));
return default;
}, 1, "", true));
PushC(o_3748, ref _mc3750[387], Call(box_12, V.Undef, ((V)(0D)), ((V)(59.6)), ((V)(14D)), ((V)(26D)), ((V)(5D)), ((V)(24D)), ((V)("#2c2d31")), Call(mt_34, V.Undef, Lit(ref _sh[532], _ln[532], ((V)(2D))))));
Call(rep_39, V.Undef, ((V)(12D)), Fn((V _arrowThis3784, int _argc3777, V i_3783, V _a3780, V _a3781, V _a3782, V[] _rest3778) => {
MC[] _mc3785 = _mc;
return PushC(o_3748, ref _mc3785[388], Call(ball_15, V.Undef, ((V)(((-8D) + ((ToNum(i_3783) % 4D) * 5.4)))), ((V)(64.6)), ((V)((5D + (System.Math.Floor((ToNum(i_3783) / 4D)) * 5D)))), ((V)(1.1)), (((ToNum(i_3783) % 4D) == 3D) ? ((V)("#ff6ad5")) : CH_28), Call(mt_34, V.Undef, Lit(ref _sh[533], _ln[533], ((V)(0.6)), ((V)(2D)), ((V)(6D))))));
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3793, int _argc3786, V i_3792, V _a3789, V _a3790, V _a3791, V[] _rest3787) => {
MC[] _mc3794 = _mc;
return PushC(o_3748, ref _mc3794[389], Call(box_12, V.Undef, ((V)(((-6D) + (ToNum(i_3792) * 6D)))), ((V)(64.6)), ((V)(20D)), ((V)(1.6)), ((V)(1D)), ((V)(6D)), ((V)("#9aa3a8")), Call(mt_34, V.Undef, Lit(ref _sh[534], _ln[534], ((V)(0.3))))));
}, 1, "", true));
InvokeC(o_3748, "push", ref _mc3750[390], Call(box_12, V.Undef, ((V)(0D)), ((V)(10.6)), ((V)((-24D))), ((V)(36D)), ((V)(22D)), ((V)(30D)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[535], _ln[535], ((V)(6D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(32.6)), ((V)((-36D))), ((V)(38D)), ((V)(64D)), ((V)(8D)), VEL_75, Call(fb_37, V.Undef, Lit(ref _sh[536], _ln[536], ((V)(16D)), ((V)(0D))))));
Call(tuftGrid_81, V.Undef, o_3748, ((V)((-14D))), ((V)(14D)), ((V)(40D)), ((V)(90D)), ((V)((-31.6))), ((V)(4D)), ((V)(4D)), VEL_75, GOLD_27);
InvokeC(o_3748, "push", ref _mc3750[391], Call(solid_11, V.Undef, Lit(ref _sh[537], _ln[537], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)(80D))), ((V)(21D)), ((V)(18D)), ((V)(2.4)), ((V)(0.15)), ((V)((PI_31 - 0.15))), ((V)(12D)), Arr(Arr(((V)((-40.4))), ((V)(0D))), Arr(((V)((-31.6))), ((V)(0D)))), GOLD_27, ((V)("metal")))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(99D)), ((V)((-36D))), ((V)(3.6)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[538], _ln[538], ((V)(4D))))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3750[393], Fn((V _arrowThis3802, int _argc3795, V s_3801, V _a3798, V _a3799, V _a3800, V[] _rest3796) => {
MC[] _mc3803 = _mc;
return PushC(o_3748, ref _mc3803[392], Call(box_12, V.Undef, ((V)((ToNum(s_3801) * 20D))), ((V)(10.6)), ((V)((-24D))), ((V)(4D)), ((V)(30D)), ((V)(30D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[539], _ln[539], ((V)(2D))))));
}, 1, "", true));
InvokeC(Arr(((V)((-72D))), ((V)(72D))), "forEach", ref _mc3750[395], Fn((V _arrowThis3811, int _argc3804, V x_3810, V _a3807, V _a3808, V _a3809, V[] _rest3805) => {
MC[] _mc3812 = _mc;
return InvokeC(o_3748, "push", ref _mc3812[394], Call(cyl_14, V.Undef, x_3810, ((V)(10.6)), ((V)((-36D))), ((V)(2.4)), ((V)(128D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[540], _ln[540], ((V)(10D))))), Call(ball_15, V.Undef, x_3810, ((V)(138D)), ((V)((-36D))), ((V)(3.4)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[541], _ln[541], ((V)(4D))))));
}, 1, "", true));
InvokeC(o_3748, "push", ref _mc3750[396], Call(slabX_17, V.Undef, ((V)(0D)), ((V)(136D)), ((V)((-36D))), ((V)(148D)), ((V)(3D)), ((V)(3D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[542], _ln[542], ((V)(1D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(118D)), ((V)((-36D))), ((V)(0.5)), ((V)(18D)), ((V)("#9aa3a8")), Lit(ref _sh[543], _ln[543], ((V)(4D)))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(94D)), ((V)((-36D))), ((V)(12D)), ((V)("#cfd6e0")), Call(mt_34, V.Undef, Lit(ref _sh[544], _ln[544], ((V)(8D)), ((V)(18D))))));
PushC(o_3748, ref _mc3750[397], Call(ball_15, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(30.6)), ((V)(6D)), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[545], _ln[545], ((V)(0.3)), ((V)(4D))))));
Call(rep_39, V.Undef, ((V)(3D)), Fn((V _arrowThis3820, int _argc3813, V i_3819, V _a3816, V _a3817, V _a3818, V[] _rest3814) => {
MC[] _mc3821 = _mc;
return PushC(o_3748, ref _mc3821[398], Call(cyl_14, V.Undef, ((V)(((-6D) + (ToNum(i_3819) * 6D)))), ((V)(40D)), ((V)(30.6)), ((V)(1.4)), ((V)((7D + ((ToNum(i_3819) % 2D) * 3D)))), GOLD_27, Call(mt_34, V.Undef, Lit(ref _sh[546], _ln[546], ((V)(6D)), ((V)(0.9))))));
}, 1, "", true));
return o_3748;
return default;
}, 1, "build", true), Fn((V _arrowThis3829, int _argc3822, V c_3828, V _a3825, V _a3826, V _a3827, V[] _rest3823) => {
MC[] _mc3847 = _mc;
IC[] _ic3836 = _ic;
V u_3830 = default;
JsStrBuf f_3831 = null;
JsStrBuf under_3832 = null;
V bc_3833 = default;
V e0_3834 = default;
V e1_3835 = default;
u_3830 = GetC(c_3828, "k", ref _ic3836[121]);
f_3831 = new JsStrBuf("");
under_3832 = JsStrBuf.Local("");
InvokeC(Arr(((V)((-42D))), ((V)(38D))), "forEach", ref _mc3847[399], Fn((V _arrowThis3845, int _argc3837, V x_3843, V i_3844, V _a3841, V _a3842, V[] _rest3838) => {
IC[] _ic3846 = _ic;
f_3831.S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3828, "p", ref _ic3846[122]), ((V)(65D)))).S(" translate(").V(x_3843).S(" 15)\"><g>").V(Call(at_41, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(1.8)))).S("<path d=\"M0 -10A10 10 0 0 1 10 0\" fill=\"none\" stroke=\"#9aa3a8\" stroke-width=\"0.8\"/><path d=\"M0 7A7 7 0 0 1 -7 0\" fill=\"none\" stroke=\"#6b6f7a\" stroke-width=\"0.6\"/><rect x=\"-0.6\" y=\"-10\" width=\"1.2\" height=\"3\" fill=\"").V(GOLD_27).S("\"/></g></g>");
return default;
}, 2, "", true));
bc_3833 = InvokeC(c_3828, "p", ref _mc3847[400], ((V)(0D)), ((V)(106D)), ((V)((-36D))));
Call(rep_39, V.Undef, ((V)(6D)), Fn((V _arrowThis3855, int _argc3848, V i_3854, V _a3851, V _a3852, V _a3853, V[] _rest3849) => {
f_3831.S("<g transform=\"translate(").V(Call(P2_42, V.Undef, bc_3833)).S(")\"><g>").V(Call(at_41, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N(((-40D) + (ToNum(i_3854) * 16D))).S(";").N((40D - (ToNum(i_3854) * 16D))).S(";").N(((-40D) + (ToNum(i_3854) * 16D))).End())), ((V)((3D + (ToNum(i_3854) * 0.35)))))).S("<path d=\"M0 0L").V(Call(f1_23, V.Undef, ((V)(((-6D) * ToNum(u_3830)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((130D * ToNum(u_3830)))))).S("L").V(Call(f1_23, V.Undef, ((V)((6D * ToNum(u_3830)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((130D * ToNum(u_3830)))))).S("Z\" fill=\"").V(GetIdx(NE_26, (ToNum(i_3854) % 6D))).S("\" opacity=\"0.16\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(4D)), ((V)(((-ToNum(i_3854)) * 0.6))))).S("</path></g></g>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(8D)), Fn((V _arrowThis3863, int _argc3856, V i_3862, V _a3859, V _a3860, V _a3861, V[] _rest3857) => {
MC[] _mc3866 = _mc;
double a_3864 = 0;
V q_3865 = default;
a_3864 = (((ToNum(i_3862) / 8D) * 2D) * PI_31);
q_3865 = InvokeC(c_3828, "p", ref _mc3866[401], ((V)((FdLibm.Cos(a_3864) * 9D))), ((V)((106D + (FdLibm.Sin(a_3864) * 9D)))), ((V)(((-36D) + 10D))));
f_3831.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_3865, 0)) - (1.2 * ToNum(u_3830))))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_3865, 1)) - (1.2 * ToNum(u_3830))))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_3830)))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(u_3830)))))).S("\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(1.6)), ((V)(((-ToNum(i_3862)) * 0.2))))).S("</rect>");
return default;
}, 1, "", true));
Call(rep_39, V.Undef, ((V)(10D)), Fn((V _arrowThis3874, int _argc3867, V i_3873, V _a3870, V _a3871, V _a3872, V[] _rest3868) => {
return ((V)(f_3831.V(Call(spark_52, V.Undef, c_3828, ((V)(((-60D) + ((ToNum(i_3873) % 5D) * 30D)))), ((V)((18D + (System.Math.Floor((ToNum(i_3873) / 5D)) * 22D)))), ((V)(30.2)), ((V)(0.55)), ((V)(((-ToNum(i_3873)) * 0.29))), ((V)("#ffffff")), ((V)(1.4)))).Str));
}, 1, "", true));
e0_3834 = InvokeC(c_3828, "p", ref _mc3847[402], ((V)((-78D))), ((V)(10.4)), ((V)(45.6)));
e1_3835 = InvokeC(c_3828, "p", ref _mc3847[403], ((V)(78D)), ((V)(10.4)), ((V)(45.6)));
f_3831.S("<path d=\"M").V(Call(P2_42, V.Undef, e0_3834)).S("L").V(Call(P2_42, V.Undef, e1_3835)).S("\" stroke=\"#ff6ad5\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_3830)))))).S("\" stroke-dasharray=\"").V(Call(f1_23, V.Undef, ((V)((4D * ToNum(u_3830)))))).S(" ").V(Call(f1_23, V.Undef, ((V)((3D * ToNum(u_3830)))))).S("\" filter=\"url(#gw2)\">").V(Call(an_40, V.Undef, ((V)("stroke")), NEV_53, ((V)(3D)))).V(Call(an_40, V.Undef, ((V)("stroke-dashoffset")), ((V)(JsStrBuf.Begin().S("0;-").V(Call(f1_23, V.Undef, ((V)((14D * ToNum(u_3830)))))).End())), ((V)(0.8)))).S("</path>");
under_3832.Set(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_46, V.Undef, GetC(c_3828, "p", ref _ic3836[123]), ((V)(0.3)))).S("\"><ellipse rx=\"96\" ry=\"66\" fill=\"#8f7bff\" opacity=\"0.25\">").V(Call(an_40, V.Undef, ((V)("fill")), NEV_53, ((V)(4D)))).V(Call(an_40, V.Undef, ((V)("opacity")), ((V)("0.12;0.32;0.12")), ((V)(0.9)))).S("</ellipse></g>").End());
return Lit(ref _sh[547], _ln[547], GLOW_48, ((V)(under_3832.Str)), ((V)(f_3831.Str)));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic528[124]);
LED_DEFS_82 = ((V)("<filter id=\"lgb\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.4\"/></filter><filter id=\"lgp\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"5\"/></filter>"));
SetC(RD_8, "H2LED", ledFloor_83, ref _ic528[125]);
draw0_85 = GetC(RD_8, "draw", ref _ic528[126]);
SetC(RD_8, "draw", Fn((V _arrowThis3883, int _argc3875, V r_3881, V o_3882, V _a3879, V _a3880, V[] _rest3876) => {
MC[] _mc3891 = _mc;
IC[] _ic3885 = _ic;
V res_3884 = default;
res_3884 = Call(draw0_85, V.Undef, r_3881, o_3882);
if (Truthy(((!(Truthy(res_3884)) ? V.True : V.False) is var _t3886 && Truthy(_t3886) ? _t3886 : GetC(res_3884, "_p2", ref _ic3885[127])))) {
return res_3884;
}
SetC(res_3884, "_p2", ((V)(1D)), ref _ic3885[128]);
try {
if (Truthy(((((SEqS(GetC(r_3881, "room", ref _ic3885[129]), "CLB") ? V.True : V.False) is var _t3887 && !Truthy(_t3887) ? _t3887 : GetC(res_3884, "surf", ref _ic3885[130])) is var _t3888 && !Truthy(_t3888) ? _t3888 : GetC(res_3884, "svg", ref _ic3885[131])) is var _t3889 && !Truthy(_t3889) ? _t3889 : ((SEqS(GetC(res_3884, "kind", ref _ic3885[132]), "floor") || SEqS(GetC(res_3884, "kind", ref _ic3885[133]), "wall")) ? V.True : V.False)))) {
V add_3890 = default;
add_3890 = (SEqS(GetC(res_3884, "kind", ref _ic3885[136]), "floor") ? Call(ledFloor_83, V.Undef, GetC(r_3881, "tier", ref _ic3885[134])) : Call(ledWall_84, V.Undef, GetC(r_3881, "tier", ref _ic3885[135])));
SetC(res_3884, "svg", InvokeC(GetC(res_3884, "svg", ref _ic3885[137]), "replace", ref _mc3891[404], NewRegExp(RX12, "<\\/svg>\\s*$", ""), ((V)(JsStrBuf.Begin().V(add_3890).S("</svg>").End()))), ref _ic3885[138]);
SetC(res_3884, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic3885[141]), V.Undef, GetC(res_3884, "svg", ref _ic3885[140]))).End())), ref _ic3885[142]);
SetC(res_3884, "led", ((V)(1D)), ref _ic3885[143]);
} else {
if (!(Truthy(GetC(res_3884, "surf", ref _ic3885[144])))) {
V D_3892 = default;
D_3892 = GetK(GetC(X_9, "CAT", ref _ic3885[145]), ((V)(JsStrBuf.Begin().S("rv_").V(GetC(r_3881, "id", ref _ic3885[146])).S("_").V(GetC(r_3881, "tier", ref _ic3885[147])).S("_").N(((double)(ToInt32(ToNum((o_3882 is var _t3893 && !Truthy(_t3893) ? _t3893 : GetC(o_3882, "ci", ref _ic3885[148])))) | ToInt32(0D)))).S("_").V(((o_3882 is var _t3894 && !Truthy(_t3894) ? _t3894 : GetC(o_3882, "st", ref _ic3885[149])) is var _t3895 && Truthy(_t3895) ? _t3895 : ((V)("")))).End())));
if (Truthy(((D_3892 is var _t3896 && !Truthy(_t3896) ? _t3896 : GetC(D_3892, "flat", ref _ic3885[150])) is var _t3898 && Truthy(_t3898) ? _t3898 : InvokeC(NewRegExp(RX13, "^(rug2|rug|mat)$", ""), "test", ref _mc3891[406], GetI(InvokeC((GetC(res_3884, "arch", ref _ic3885[151]) is var _t3897 && Truthy(_t3897) ? _t3897 : ((V)(""))), "split", ref _mc3891[405], ((V)("."))), 0))))) {
SetC(res_3884, "flat", (true ? V.True : V.False), ref _ic3885[152]);
}
}
}
} catch (System.Exception _ex3899) {
V e_3900 = default;
e_3900 = Caught(_ex3899);
InvokeC(GV("console", ref _ic3885[154]), "warn", ref _mc3891[407], ((V)("reno plus2")), GetC(r_3881, "id", ref _ic3885[153]), e_3900);
}
return res_3884;
return default;
}, 2, "", true), ref _ic528[155]);
SET2_86 = Lit(ref _sh[559], _ln[559], Lit(ref _sh[549], _ln[549], ((V)("microPop"))), Lit(ref _sh[550], _ln[550], ((V)("popper")), ((V)("Pops live"))), Lit(ref _sh[551], _ln[551], ((V)("popCart")), ((V)("Pops live"))), Lit(ref _sh[553], _ln[553], ((V)("popCart")), Lit(ref _sh[552], _ln[552], ((V)(1D))), ((V)("Pops live"))), Lit(ref _sh[554], _ln[554], ((V)("candyBar")), ((V)("Live dispenser"))), Lit(ref _sh[555], _ln[555], ((V)("popBucket"))), Lit(ref _sh[556], _ln[556], ((V)("candyBox"))), Lit(ref _sh[557], _ln[557], ((V)("cereal"))), Lit(ref _sh[558], _ln[558], ((V)("holoStage")), ((V)("Live hologram")), ((V)("A dancing hologram on a glowing emitter, inside a ring of walnut acoustic fins that pulse with the music. Loops forever."))));
ROYAL_87 = Lit(ref _sh[560], _ln[560], ((V)(0D)), ((V)(30D)), ((V)("Legendary")), ((V)("Royal Collection")), ((V)("Royal Collection: the most expensive piece in this room.")));
ADD2_88 = Arr(Arr(((V)("LIV")), ((V)(111D)), ((V)(11D)), ((V)(11D)), ((V)("Center Table")), ((V)("Gilded Rococo Marble Coffee Table with Crystal Decanters")), ((V)("luxCoffee")), ((V)(62000D))), Arr(((V)("KIT")), ((V)(108D)), ((V)(13D)), ((V)(23D)), ((V)("Patisserie Display")), ((V)("Royal Patisserie Display Case with Cakes, Macarons & Croissants")), ((V)("luxPatis")), ((V)(70000D))), Arr(((V)("MOV")), ((V)(101D)), ((V)(10D)), ((V)(10D)), ((V)("Primary Sofa / Row")), ((V)("Royal Velvet Cinema Recliner Row with Gold Cup Holders")), ((V)("luxRecliner")), ((V)(72000D))), Arr(((V)("MOV")), ((V)(102D)), ((V)(15D)), ((V)(15D)), ((V)("Snack Station")), ((V)("Gilded Grand Cinema Popcorn Carriage")), ((V)("popCart")), ((V)(64000D)), Lit(ref _sh[562], _ln[562], Lit(ref _sh[561], _ln[561], ((V)(1D))))), Arr(((V)("BTH")), ((V)(101D)), ((V)(5D)), ((V)(5D)), ((V)("Primary Tub")), ((V)("Royal Burgundy & 24K Gold Clawfoot Soaking Tub")), ((V)("luxTub")), ((V)(74000D))), Arr(((V)("BTH")), ((V)(102D)), ((V)(8D)), ((V)(8D)), ((V)("Washbasin")), ((V)("Black Onyx & Gold Double Vanity with Round Mirrors")), ((V)("luxVanity")), ((V)(62000D))), Arr(((V)("BED")), ((V)(101D)), ((V)(5D)), ((V)(5D)), ((V)("Primary Bed")), ((V)("Royal Gold Four-Poster Canopy Bed with Velvet Drapes")), ((V)("luxBed")), ((V)(75000D))), Arr(((V)("BED")), ((V)(102D)), ((V)(11D)), ((V)(11D)), ((V)("Drawer Chest")), ((V)("Mirrored Gold Vanity Dresser with Crystal Knobs")), ((V)("luxDresser")), ((V)(62000D))), Arr(((V)("YRD")), ((V)(106D)), ((V)(5D)), ((V)(5D)), ((V)("Aquatic Centerpiece")), ((V)("Carrara Marble Tiered Fountain with Gold Swans")), ((V)("luxFountain")), ((V)(70000D))), Arr(((V)("YRD")), ((V)(107D)), ((V)(8D)), ((V)(8D)), ((V)("Primary Outdoor Seating")), ((V)("Gilded Garden Gazebo Daybed with Silk Drapes")), ((V)("luxDaybed")), ((V)(64000D))), Arr(((V)("CLB")), ((V)(111D)), ((V)(11D)), ((V)(11D)), ((V)("VIP Lounge Sofa")), ((V)("Royal VIP Velvet Booth with Gold Champagne Tower")), ((V)("luxBooth")), ((V)(75000D))), Arr(((V)("CLB")), ((V)(112D)), ((V)(5D)), ((V)(5D)), ((V)("DJ Console")), ((V)("Gold Mirror-Ball DJ Throne Booth")), ((V)("luxDJ")), ((V)(68000D))));
BUMP_89 = Lit(ref _sh[563], _ln[563], ((V)(68000D)), ((V)(66000D)));
edit1_90 = GetC(RD_8, "edit", ref _ic528[156]);
SetC(RD_8, "edit", Fn((V _arrowThis3908, int _argc3901, V rows_3907, V _a3904, V _a3905, V _a3906, V[] _rest3902) => {
MC[] _mc3920 = _mc;
V R_3909 = default;
V bon_3910 = default;
R_3909 = InvokeC(Call(edit1_90, V.Undef, rows_3907), "map", ref _mc3920[408], Fn((V _arrowThis3918, int _argc3911, V r_3917, V _a3914, V _a3915, V _a3916, V[] _rest3912) => {
IC[] _ic3919 = _ic;
return (Truthy(GetK(SET2_86, GetC(r_3917, "id", ref _ic3919[158]))) ? Object_assign(NewObj(0).V, r_3917, GetK(SET2_86, GetC(r_3917, "id", ref _ic3919[157]))) : r_3917);
}, 1, "", true));
bon_3910 = Fn((V _arrowThis3928, int _argc3921, V r_3927, V _a3924, V _a3925, V _a3926, V[] _rest3922) => {
IC[] _ic3929 = _ic;
return ((V)(JsStrBuf.Begin().S("+45 ").V(GetC(r_3927, "stat", ref _ic3929[159])).End()));
}, 1, "", true);
R_3909 = InvokeC(R_3909, "map", ref _mc3920[409], Fn((V _arrowThis3937, int _argc3930, V r_3936, V _a3933, V _a3934, V _a3935, V[] _rest3931) => {
IC[] _ic3938 = _ic;
return (Truthy(GetK(BUMP_89, GetC(r_3936, "id", ref _ic3938[161]))) ? Object_assign(NewObj(0).V, r_3936, ROYAL_87, Lit(ref _sh[564], _ln[564], GetK(BUMP_89, GetC(r_3936, "id", ref _ic3938[160])), Call(bon_3910, V.Undef, r_3936))) : r_3936);
}, 1, "", true));
InvokeC(ADD2_88, "forEach", ref _mc3920[414], Fn((V _arrowThis3964, int _argc3939, V _a3941, V _a3942, V _a3943, V _a3944, V[] _rest3940) => {
MC[] _mc3976 = _mc;
V same_3965 = default;
V b_3966 = default;
V room_3947 = default;
V num_3949 = default;
V bs_3951 = default;
V slot_3953 = default;
V slotName_3955 = default;
V name_3957 = default;
V spec_3959 = default;
V cost_3961 = default;
V ex_3963 = default;
{ V _t3945 = ListOf(_a3941);
{ V _t3946 = GetIdx(_t3945, 0D);
room_3947 = _t3946; }
{ V _t3948 = GetIdx(_t3945, 1D);
num_3949 = _t3948; }
{ V _t3950 = GetIdx(_t3945, 2D);
bs_3951 = _t3950; }
{ V _t3952 = GetIdx(_t3945, 3D);
slot_3953 = _t3952; }
{ V _t3954 = GetIdx(_t3945, 4D);
slotName_3955 = _t3954; }
{ V _t3956 = GetIdx(_t3945, 5D);
name_3957 = _t3956; }
{ V _t3958 = GetIdx(_t3945, 6D);
spec_3959 = _t3958; }
{ V _t3960 = GetIdx(_t3945, 7D);
cost_3961 = _t3960; }
{ V _t3962 = GetIdx(_t3945, 8D);
ex_3963 = _t3962; }
}
same_3965 = InvokeC(rows_3907, "filter", ref _mc3976[410], Fn((V _arrowThis3974, int _argc3967, V r_3973, V _a3970, V _a3971, V _a3972, V[] _rest3968) => {
IC[] _ic3975 = _ic;
return (SEq(GetC(r_3973, "room", ref _ic3975[162]), room_3947) ? V.True : V.False);
}, 1, "", true));
b_3966 = (InvokeC(same_3965, "find", ref _mc3976[411], Fn((V _arrowThis3984, int _argc3977, V r_3983, V _a3980, V _a3981, V _a3982, V[] _rest3978) => {
IC[] _ic3985 = _ic;
return ((SEqN(GetC(r_3983, "tier", ref _ic3985[163]), 5D) && SEq(GetC(r_3983, "slot", ref _ic3985[164]), bs_3951)) ? V.True : V.False);
}, 1, "", true)) is var _t3995 && Truthy(_t3995) ? _t3995 : InvokeC(same_3965, "find", ref _mc3976[412], Fn((V _arrowThis3993, int _argc3986, V r_3992, V _a3989, V _a3990, V _a3991, V[] _rest3987) => {
IC[] _ic3994 = _ic;
return (SEqN(GetC(r_3992, "tier", ref _ic3994[165]), 5D) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(b_3966)) {
PushC(R_3909, ref _mc3976[413], Object_assign(NewObj(0).V, b_3966, ROYAL_87, Lit(ref _sh[565], _ln[565], ((V)(JsStrBuf.Begin().V(room_3947).S("-").V(num_3949).End())), slot_3953, slotName_3955, name_3957, spec_3959, cost_3961, Call(bon_3910, V.Undef, b_3966), ((V)(1D))), (ex_3963 is var _t3996 && Truthy(_t3996) ? _t3996 : NewObj(0).V)));
}
return default;
}, 1, "", true));
return R_3909;
return default;
}, 1, "", true), ref _ic528[166]);
FOOD2_91 = Arr(((V)("fFruitBowl")), ((V)("fCake")), ((V)("fDonuts")), ((V)("fCupcakes")), ((V)("fCookies")), ((V)("fPizza")));
SetC(RD_8, "food", Fn((V _arrowThis4004, int _argc3997, V i_4003, V _a4000, V _a4001, V _a4002, V[] _rest3998) => {
MC[] _mc4005 = _mc;
return InvokeC(RD_8, "draw", ref _mc4005[415], Lit(ref _sh[566], _ln[566], ((V)(JsStrBuf.Begin().S("FOOD2-").V(i_4003).End())), ((V)("snack")), ((V)(2D)), ((V)("KIT")), ((V)(0D)), GetIdx(FOOD2_91, (ToNum(i_4003) % ToNum(GetLen(FOOD2_91))))));
}, 1, "", true), ref _ic528[167]);
Object_assign(RD_8, Lit(ref _sh[567], _ln[567], ((V)(1D)), ledFloor_83, ledWall_84));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
