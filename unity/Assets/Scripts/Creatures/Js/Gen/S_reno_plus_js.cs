// reno-plus.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus_js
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
        static System.Text.RegularExpressions.Regex RX14;
        static System.Text.RegularExpressions.Regex RX15;
        static System.Text.RegularExpressions.Regex RX16;
        static System.Text.RegularExpressions.Regex RX17;
        static System.Text.RegularExpressions.Regex RX18;
        static System.Text.RegularExpressions.Regex RX19;
        static System.Text.RegularExpressions.Regex RX20;
        static System.Text.RegularExpressions.Regex RX21;
        static System.Text.RegularExpressions.Regex RX22;
        static System.Text.RegularExpressions.Regex RX23;
        static System.Text.RegularExpressions.Regex RX24;
        static System.Text.RegularExpressions.Regex RX25;
        static System.Text.RegularExpressions.Regex RX26;
        static System.Text.RegularExpressions.Regex RX27;
        static System.Text.RegularExpressions.Regex RX28;
        static System.Text.RegularExpressions.Regex RX29;
        static System.Text.RegularExpressions.Regex RX30;
        static System.Text.RegularExpressions.Regex RX31;
        static System.Text.RegularExpressions.Regex RX32;
        static System.Text.RegularExpressions.Regex RX33;
        static System.Text.RegularExpressions.Regex RX34;
        static System.Text.RegularExpressions.Regex RX35;
        static System.Text.RegularExpressions.Regex RX36;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("[^a-z]+", "g");
RX1 = JsRegExp.Compile("\\s+", "g");
RX2 = JsRegExp.Compile("Hearth Feature|Outdoor Hearth", "");
RX3 = JsRegExp.Compile("\"", "g");
RX4 = JsRegExp.Compile(">", "g");
RX5 = JsRegExp.Compile("<", "g");
RX6 = JsRegExp.Compile("&", "g");
RX7 = JsRegExp.Compile("pit sofa|curved|conversation", "");
RX8 = JsRegExp.Compile("horseshoe|u-shaped|booth", "");
RX9 = JsRegExp.Compile("l-shaped|sectional|banquette", "");
RX10 = JsRegExp.Compile("two-seater|loveseat|2-seat|pair|bench", "");
RX11 = JsRegExp.Compile("levitat|floating|anti-grav|zero-g|hover", "");
RX12 = JsRegExp.Compile("wingback|throne", "");
RX13 = JsRegExp.Compile("tufted|chesterfield|wingback", "");
RX14 = JsRegExp.Compile("^#(e|f|d)", "i");
RX15 = JsRegExp.Compile("^#(e|f)", "i");
RX16 = JsRegExp.Compile("boucl\u00e9|boucle|upholstered|dining armchair", "");
RX17 = JsRegExp.Compile("papasan", "");
RX18 = JsRegExp.Compile("thonet|bentwood|cane", "");
RX19 = JsRegExp.Compile("windsor|spindle", "");
RX20 = JsRegExp.Compile("folding", "");
RX21 = JsRegExp.Compile("brass|gold", "");
RX22 = JsRegExp.Compile("levitat|hydraulic", "");
RX23 = JsRegExp.Compile("emerald", "");
RX24 = JsRegExp.Compile("leather|tractor", "");
RX25 = JsRegExp.Compile("countertop|portable|mini", "");
RX26 = JsRegExp.Compile("wood-panel|integrated", "");
RX27 = JsRegExp.Compile("plasma|robotic", "");
RX28 = JsRegExp.Compile("obsidian", "");
RX29 = JsRegExp.Compile("navy", "");
RX30 = JsRegExp.Compile("^chair(?=$|[.@*+])", "");
RX31 = JsRegExp.Compile("^pit(?=$|[.@*+])", "");
RX32 = JsRegExp.Compile("^usofa(?=$|[.@*+])", "");
RX33 = JsRegExp.Compile("^lsofa(?=$|[.@*+])", "");
RX34 = JsRegExp.Compile("^armchair(?=$|[.@*+])", "");
RX35 = JsRegExp.Compile("^(sofa|longSofa)(?=$|[.@*+])", "");
RX36 = JsRegExp.Compile("\\b(burgundy|crimson|red|cherry|mustard|yellow|orange|lavender|purple|plum|navy|blue|teal|mint|sage|green|emerald|olive|charcoal|black|white|cream|ivory|gray|grey|silver|gold|golden|pastel|cobalt|beige)\\b", "gi");
_ic = NewIC(244);
_mc = NewMC(366);
_sh = new Shape[646];
_ln = new string[][] {
new string[] { "n", "c" },
new string[] { "id", "slot", "slotName", "name", "spec", "add" },
new string[] { "mat" },
new string[] { "length" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "x", "z", "a" },
new string[] { "x", "z", "h" },
new string[] { "rz", "op", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "soft", "mat" },
new string[] { "n", "soft", "mat" },
new string[] { "yaw" },
new string[] { "k", "n", "soft", "shine" },
new string[] { "w", "d", "act", "seats", "anim", "pad", "build" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "k", "n" },
new string[] { "n", "rg" },
new string[] { "rz", "op", "n" },
new string[] { "r" },
new string[] { "r", "bev", "mat" },
new string[] { "r" },
new string[] { "r", "bev", "mat" },
new string[] { "r", "soft", "mat" },
new string[] { "k", "n" },
new string[] { "r", "soft", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft" },
new string[] { "r", "soft" },
new string[] { "r" },
new string[] { "w", "d", "act", "seats", "anim", "pad", "build" },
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
new string[] { "r", "mat", "noOut" },
new string[] { "k", "n", "noOut" },
new string[] { "r", "soft", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "mat", "noOut" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "r", "soft", "mat" },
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
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "noOut" },
new string[] { "mat" },
new string[] { "mat" },
new string[] { "r", "noOut", "mat" },
new string[] { "sy", "k", "n" },
new string[] { "r", "noOut" },
new string[] { "r", "mat", "noOut" },
new string[] { "r", "bev", "soft", "mat" },
new string[] { "r", "soft", "mat" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "rg" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r", "soft", "mat" },
new string[] { "k", "n", "noOut" },
new string[] { "k", "n" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "x", "z", "h" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "soft", "mat" },
new string[] { "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "soft", "mat" },
new string[] { "r", "soft", "mat" },
new string[] { "k", "n", "noOut" },
new string[] { "k", "n", "noOut" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n", "rg", "mat" },
new string[] { "r" },
new string[] { "rz", "rg", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat" },
new string[] { "n", "mat" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n", "rg", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "n", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat" },
new string[] { "r", "mat" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n", "rg" },
new string[] { "r" },
new string[] { "n", "soft", "mat" },
new string[] { "n" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "rz", "rg", "mat" },
new string[] { "n", "mat" },
new string[] { "sy", "sz", "k", "n", "soft", "shine" },
new string[] { "w", "d", "round", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "soft" },
new string[] { "w", "d", "act", "seats", "build" },
new string[] { "x", "z", "h" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n", "op" },
new string[] { "n", "op" },
new string[] { "n", "rg", "soft" },
new string[] { "n", "rg" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "rz", "rg", "mat" },
new string[] { "n" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "rz", "rg", "shine" },
new string[] { "n", "noOut" },
new string[] { "w", "d", "round", "act", "seats", "anim", "pad", "build" },
new string[] { "x", "z", "h" },
new string[] { "sy", "k", "n", "soft", "shine", "mat" },
new string[] { "n", "noOut" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n", "noOut" },
new string[] { "w", "d", "round", "act", "squish", "seats", "wrap", "build" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "k", "n" },
new string[] { "front" },
new string[] { "w", "d", "mount", "build", "fx" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "k", "n" },
new string[] { "sx", "sy", "k" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "mount", "build", "fx" },
new string[] { "r", "mat" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "mat" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "r", "op", "mat" },
new string[] { "k", "n" },
new string[] { "r", "op", "noOut" },
new string[] { "defs", "front" },
new string[] { "w", "d", "mount", "build", "fx" },
new string[] { "defs", "front" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "r", "bev", "mat" },
new string[] { "r", "op", "noOut" },
new string[] { "n", "rg" },
new string[] { "n", "rg" },
new string[] { "n", "rg", "op", "mat" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r", "noOut", "op" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r" },
new string[] { "r", "bev", "mat" },
new string[] { "r", "bev", "mat" },
new string[] { "r" },
new string[] { "r", "op", "mat" },
new string[] { "r", "op", "noOut" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r", "rb", "mat" },
new string[] { "r", "rb", "noOut" },
new string[] { "build", "wrap" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "layers", "build", "fx" },
new string[] { "sx", "k", "n" },
new string[] { "sx", "k", "n" },
new string[] { "r", "mat" },
new string[] { "r", "op", "noOut" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r", "bev", "mat" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "noOut" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "n", "mat" },
new string[] { "sy", "k", "n" },
new string[] { "sy", "k", "n" },
new string[] { "n", "op" },
new string[] { "r", "noOut" },
new string[] { "r", "mat" },
new string[] { "r", "op" },
new string[] { "n" },
new string[] { "front" },
new string[] { "w", "d", "anim", "build", "fx" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "r", "bev", "mat" },
new string[] { "r", "mat" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "mat" },
new string[] { "n", "rg" },
new string[] { "n", "noOut" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r", "bev", "mat" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "rg", "op", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "op" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "r" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n", "rg" },
new string[] { "n", "rg", "op", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "r" },
new string[] { "r", "bev", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "op" },
new string[] { "n", "mat" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "pad", "build", "fx" },
new string[] { "y", "r", "c" },
new string[] { "r", "bev" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "op" },
new string[] { "r" },
new string[] { "r" },
new string[] { "r", "op", "mat", "noOut" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "n" },
new string[] { "build", "wrap" },
new string[] { "defs", "front" },
new string[] { "w", "d", "glow", "build", "layers", "fx" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "sx", "sy", "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "k", "n" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "n", "mat", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "n", "op", "mat", "rg" },
new string[] { "n", "mat" },
new string[] { "k" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "w", "d", "build" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "n", "mat", "rg" },
new string[] { "sy", "k", "n" },
new string[] { "n", "op", "mat", "rg" },
new string[] { "k" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "n" },
new string[] { "sy", "k", "n" },
new string[] { "w", "d", "build" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "r" },
new string[] { "build", "wrap", "back" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "yaw", "r", "noOut" },
new string[] { "r", "mat" },
new string[] { "r", "noOut" },
new string[] { "r" },
new string[] { "r" },
new string[] { "noOut" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "k" },
new string[] { "r" },
new string[] { "n" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col", "mat" },
new string[] { "n", "mat" },
new string[] { "r" },
new string[] { "n" },
new string[] { "sy" },
new string[] { "r" },
new string[] { "r", "op" },
new string[] { "front" },
new string[] { "w", "d", "topH", "topZ", "topW", "layers", "build", "fx" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "r" },
new string[] { "n" },
new string[] { "build", "wrap" },
new string[] { "r" },
new string[] { "k", "n" },
new string[] { "n", "mat" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n", "mat" },
new string[] { "sy" },
new string[] { "n" },
new string[] { "sy" },
new string[] { "n", "op" },
new string[] { "n", "op" },
new string[] { "r" },
new string[] { "front" },
new string[] { "w", "d", "roam", "pad", "wrap", "layers", "build", "fx" },
new string[] { "x", "z", "h" },
new string[] { "under" },
new string[] { "sy", "k", "n", "mat" },
new string[] { "soft" },
new string[] { "op" },
new string[] { "n" },
new string[] { "n" },
new string[] { "w", "d", "round", "act", "seats", "wrap", "pad", "fx", "build" },
new string[] { "n", "mat" },
new string[] { "n", "rg", "mat" },
new string[] { "n", "mat" },
new string[] { "n" },
new string[] { "n", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r", "mat" },
new string[] { "r" },
new string[] { "r", "mat" },
new string[] { "yaw", "r", "noOut" },
new string[] { "r", "mat" },
new string[] { "n" },
new string[] { "n" },
new string[] { "sy" },
new string[] { "sy" },
new string[] { "w", "d", "topH", "topW", "build" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "noOut" },
new string[] { "op", "noOut" },
new string[] { "defs", "front" },
new string[] { "w", "d", "mount", "build", "fx" },
new string[] { "r" },
new string[] { "r", "noOut" },
new string[] { "defs", "front" },
new string[] { "w", "d", "mount", "build", "fx" },
new string[] { "r" },
new string[] { "n" },
new string[] { "r" },
new string[] { "r" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "r" },
new string[] { "defs", "front" },
new string[] { "w", "d", "build", "fx" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "name", "spec", "kind", "note" },
new string[] { "spec", "kind", "modes", "note" },
new string[] { "name", "spec", "kind", "colors", "note" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "n" },
new string[] { "spec", "sx" },
new string[] { "n" },
new string[] { "spec", "sx" },
new string[] { "n", "shape" },
new string[] { "spec", "sx" },
new string[] { "n", "shape" },
new string[] { "spec", "sx" },
new string[] { "n", "float" },
new string[] { "spec", "sx" },
new string[] { "spec" },
new string[] { "n" },
new string[] { "spec", "sx" },
new string[] { "st2" },
new string[] { "spec", "sx" },
new string[] { "n" },
new string[] { "spec", "sx" },
new string[] { "n", "float" },
new string[] { "spec", "sx" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec", "kind", "note" },
new string[] { "spec", "kind" },
new string[] { "spec", "kind" },
new string[] { "spec", "kind" },
new string[] { "spec", "kind" },
new string[] { "spec", "kind" },
new string[] { "spec", "colors" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "food" },
new string[] { "food" },
new string[] { "food" },
new string[] { "food" },
new string[] { "food" },
new string[] { "name", "spec" },
new string[] { "name", "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "spec" },
new string[] { "shape", "sink" },
new string[] { "name", "spec", "sx" },
new string[] { "shape", "lift" },
new string[] { "name", "spec", "sx" },
new string[] { "shape", "tep" },
new string[] { "name", "spec", "sx" },
new string[] { "shape", "prep" },
new string[] { "spec", "sx" },
new string[] { "spec", "note" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "name" },
new string[] { "texts", "kind" },
new string[] { "st" },
new string[] { "sx", "texts", "kind" },
new string[] { "lv" },
new string[] { "sx", "colors", "modes" },
new string[] { "r", "bev", "mat" },
new string[] { "x", "z" },
new string[] { "yaw" },
new string[] { "yaw" },
new string[] { "r", "bev", "yaw", "mat" },
new string[] { "w", "d", "act", "use", "build" },
new string[] { "note" },
new string[] { "txt0" },
new string[] { "n", "round", "wood", "top", "vein" },
new string[] { "note", "sx" },
new string[] { "n", "wood", "top", "vein" },
new string[] { "note", "sx" },
new string[] { "n", "wood", "top", "vein", "gold" },
new string[] { "note", "sx" },
new string[] { "wood" },
new string[] { "colors", "sx" },
new string[] { "gold", "st" },
new string[] { "colors", "sx" },
new string[] { "gold", "wood" },
new string[] { "colors", "sx" },
new string[] { "n", "wood" },
new string[] { "colors", "sx" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "c" },
new string[] { "n", "brass", "wood" },
new string[] { "colors", "sx" },
new string[] { "n", "st", "plinth", "pil" },
new string[] { "colors", "sx" },
new string[] { "n", "gold" },
new string[] { "colors", "sx" },
new string[] { "id", "name", "tier", "room", "slot", "spec" },
new string[] { "edit", "PLUS", "PALS", "MODES", "PAINT", "QUOTES", "SIGNTX" }
};
Call(Named(boot_251 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc3206 = _mc;
IC[] _ic245 = _ic;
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
V pillowY_20 = default;
V pillowZ_21 = default;
V shade_22 = default;
V f1_23 = default;
V N_24 = default;
V M_25 = default;
V em_26 = default;
V NE_27 = default;
V GOLD_28 = default;
V CH_29 = default;
V WH_30 = default;
V GL_31 = default;
double PI_32 = 0;
V IRON_33 = default;
V metal_34 = default;
V mt_35 = default;
V rep_36 = default;
V an_37 = default;
V at_38 = default;
V P2_39 = default;
V about_40 = default;
V @fixed_41 = default;
V n4_42 = default;
V mtx_43 = default;
V plane_44 = default;
V planeH_45 = default;
V xe_46 = default;
V bob_47 = default;
V GLOW_48 = default;
V steam_49 = default;
V drip_50 = default;
V spark_51 = default;
V bubbles_52 = default;
V plate_53 = default;
V hash_54 = default;
V rng_55 = default;
V PAINT_56 = default;
V PASTEL_57 = default;
V PALS_58 = default;
V MODES_59 = default;
V LUXC_60 = default;
V LROT_61 = default;
V POUF_62 = default;
V QUOTES_63 = default;
V SIGNTX_64 = default;
V DEL_65 = default;
V SET_66 = default;
V Q_67 = default;
V SG_68 = default;
V LED_69 = default;
V ADD_70 = default;
V COLW_71 = default;
V consolidate_72 = default;
V edit_73 = default;
V FOOD_74 = default;
if (_self1.IsNullish) _self1 = GlobalV;
consolidate_72 = Fn((V _self75, int _argc76, V R_82, V _a79, V _a80, V _a81, V[] _rest77) => {
MC[] _mc97 = _mc;
IC[] _ic85 = _ic;
V G_83 = default;
V drop_84 = default;
if (_self75.IsNullish) _self75 = GlobalV;
G_83 = New(GV("Map", ref _ic85[0]));
InvokeC(R_82, "forEach", ref _mc97[8], Fn((V _arrowThis93, int _argc86, V r_92, V _a89, V _a90, V _a91, V[] _rest87) => {
MC[] _mc96 = _mc;
IC[] _ic95 = _ic;
V k_94 = default;
k_94 = ((V)(JsStrBuf.Begin().V(GetC(r_92, "room", ref _ic95[1])).S("|").V(GetC(r_92, "slot", ref _ic95[2])).S("|").V(InvokeC(InvokeC(InvokeC(InvokeC(GetC(r_92, "name", ref _ic95[3]), "toLowerCase", ref _mc96[0]), "replace", ref _mc96[1], COLW_71, ((V)(""))), "replace", ref _mc96[2], NewRegExp(RX0, "[^a-z]+", "g"), ((V)(" "))), "trim", ref _mc96[3])).End()));
if (!(Truthy(InvokeC(G_83, "has", ref _mc96[4], k_94)))) {
InvokeC(G_83, "set", ref _mc96[5], k_94, Arr());
}
PushC(InvokeC(G_83, "get", ref _mc96[6], k_94), ref _mc96[7], r_92);
return default;
}, 1, "", true));
drop_84 = New(GV("Set", ref _ic85[4]));
InvokeC(G_83, "forEach", ref _mc97[22], Fn((V _arrowThis105, int _argc98, V g_104, V _a101, V _a102, V _a103, V[] _rest99) => {
MC[] _mc116 = _mc;
IC[] _ic130 = _ic;
V keep_106 = default;
if (Truthy(((LtN(GetLen(g_104), 2D) ? V.True : V.False) is var _t117 && Truthy(_t117) ? _t117 : InvokeC(g_104, "some", ref _mc116[9], Fn((V _arrowThis114, int _argc107, V r_113, V _a110, V _a111, V _a112, V[] _rest108) => {
IC[] _ic115 = _ic;
return GetC(r_113, "colors", ref _ic115[5]);
}, 1, "", true))))) {
return default;
}
keep_106 = GetI(g_104, 0);
SetC(keep_106, "colors", InvokeC(g_104, "map", ref _mc116[15], Fn((V _arrowThis125, int _argc118, V r_124, V _a121, V _a122, V _a123, V[] _rest119) => {
MC[] _mc128 = _mc;
IC[] _ic127 = _ic;
V w_126 = default;
w_126 = GetI((InvokeC(GetC(r_124, "name", ref _ic127[6]), "match", ref _mc128[10], COLW_71) is var _t129 && Truthy(_t129) ? _t129 : Arr(((V)("Colour")))), 0);
return Lit(ref _sh[0], _ln[0], Add(InvokeC(GetI(w_126, 0), "toUpperCase", ref _mc128[11]), InvokeC(InvokeC(w_126, "slice", ref _mc128[12], ((V)(1D))), "toLowerCase", ref _mc128[13])), GetC(InvokeC(RD_8, "colorsOf", ref _mc128[14], GetC(r_124, "name", ref _ic127[7]), ((V)("cot"))), "a", ref _ic127[8]));
return default;
}, 1, "", true)), ref _ic130[9]);
SetC(keep_106, "name", InvokeC(InvokeC(InvokeC(GetC(keep_106, "name", ref _ic130[10]), "replace", ref _mc116[16], COLW_71, ((V)(""))), "replace", ref _mc116[17], NewRegExp(RX1, "\\s+", "g"), ((V)(" "))), "trim", ref _mc116[18]), ref _ic130[11]);
InvokeC(InvokeC(g_104, "slice", ref _mc116[20], ((V)(1D))), "forEach", ref _mc116[21], Fn((V _arrowThis138, int _argc131, V r_137, V _a134, V _a135, V _a136, V[] _rest132) => {
MC[] _mc139 = _mc;
return InvokeC(drop_84, "add", ref _mc139[19], r_137);
}, 1, "", true));
return default;
}, 1, "", true));
return InvokeC(R_82, "filter", ref _mc97[24], Fn((V _arrowThis147, int _argc140, V r_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc148 = _mc;
return (!(Truthy(InvokeC(drop_84, "has", ref _mc148[23], r_146))) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "consolidate", false);
edit_73 = Fn((V _self149, int _argc150, V rows_156, V _a153, V _a154, V _a155, V[] _rest151) => {
MC[] _mc177 = _mc;
V R_157 = default;
if (_self149.IsNullish) _self149 = GlobalV;
R_157 = InvokeC(InvokeC(rows_156, "filter", ref _mc177[26], Fn((V _arrowThis174, int _argc167, V r_173, V _a170, V _a171, V _a172, V[] _rest168) => {
MC[] _mc176 = _mc;
IC[] _ic175 = _ic;
return (!(Truthy(InvokeC(DEL_65, "has", ref _mc176[25], GetC(r_173, "id", ref _ic175[14])))) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc177[27], Fn((V _arrowThis165, int _argc158, V r_164, V _a161, V _a162, V _a163, V[] _rest159) => {
IC[] _ic166 = _ic;
return (Truthy(GetK(SET_66, GetC(r_164, "id", ref _ic166[13]))) ? Object_assign(NewObj(0).V, r_164, GetK(SET_66, GetC(r_164, "id", ref _ic166[12]))) : r_164);
}, 1, "", true));
InvokeC(ADD_70, "forEach", ref _mc177[32], Fn((V _arrowThis203, int _argc178, V _a180, V _a181, V _a182, V _a183, V[] _rest179) => {
MC[] _mc215 = _mc;
V same_204 = default;
V b_205 = default;
V room_186 = default;
V num_188 = default;
V tier_190 = default;
V bs_192 = default;
V slot_194 = default;
V slotName_196 = default;
V name_198 = default;
V spec_200 = default;
V ex_202 = default;
{ V _t184 = ListOf(_a180);
{ V _t185 = GetIdx(_t184, 0D);
room_186 = _t185; }
{ V _t187 = GetIdx(_t184, 1D);
num_188 = _t187; }
{ V _t189 = GetIdx(_t184, 2D);
tier_190 = _t189; }
{ V _t191 = GetIdx(_t184, 3D);
bs_192 = _t191; }
{ V _t193 = GetIdx(_t184, 4D);
slot_194 = _t193; }
{ V _t195 = GetIdx(_t184, 5D);
slotName_196 = _t195; }
{ V _t197 = GetIdx(_t184, 6D);
name_198 = _t197; }
{ V _t199 = GetIdx(_t184, 7D);
spec_200 = _t199; }
{ V _t201 = GetIdx(_t184, 8D);
ex_202 = _t201; }
}
same_204 = InvokeC(rows_156, "filter", ref _mc215[28], Fn((V _arrowThis213, int _argc206, V r_212, V _a209, V _a210, V _a211, V[] _rest207) => {
IC[] _ic214 = _ic;
return (SEq(GetC(r_212, "room", ref _ic214[15]), room_186) ? V.True : V.False);
}, 1, "", true));
b_205 = (InvokeC(same_204, "find", ref _mc215[29], Fn((V _arrowThis223, int _argc216, V r_222, V _a219, V _a220, V _a221, V[] _rest217) => {
IC[] _ic224 = _ic;
return ((SEq(GetC(r_222, "tier", ref _ic224[16]), tier_190) && SEq(GetC(r_222, "slot", ref _ic224[17]), bs_192)) ? V.True : V.False);
}, 1, "", true)) is var _t234 && Truthy(_t234) ? _t234 : InvokeC(same_204, "find", ref _mc215[30], Fn((V _arrowThis232, int _argc225, V r_231, V _a228, V _a229, V _a230, V[] _rest226) => {
IC[] _ic233 = _ic;
return (SEq(GetC(r_231, "tier", ref _ic233[18]), tier_190) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(b_205)) {
PushC(R_157, ref _mc215[31], Object_assign(NewObj(0).V, b_205, Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().V(room_186).S("-").V(num_188).End())), slot_194, slotName_196, name_198, spec_200, ((V)(1D))), ex_202));
}
return default;
}, 1, "", true));
R_157 = Call(consolidate_72, V.Undef, R_157);
InvokeC(R_157, "forEach", ref _mc177[34], Fn((V _arrowThis242, int _argc235, V r_241, V _a238, V _a239, V _a240, V[] _rest236) => {
MC[] _mc244 = _mc;
IC[] _ic243 = _ic;
if ((SEqS(GetC(r_241, "room", ref _ic243[19]), "YRD") && ((SEqN(GetC(r_241, "slot", ref _ic243[20]), 16D) || SEqN(GetC(r_241, "slot", ref _ic243[21]), 17D)) || SEqN(GetC(r_241, "slot", ref _ic243[22]), 21D)))) {
SetC(r_241, "catO", ((V)("Games")), ref _ic243[23]);
}
if (Truthy(InvokeC(NewRegExp(RX2, "Hearth Feature|Outdoor Hearth", ""), "test", ref _mc244[33], GetC(r_241, "slotName", ref _ic243[24])))) {
SetC(r_241, "live", ((V)("Live fire")), ref _ic243[25]);
}
return default;
}, 1, "", true));
return R_157;
return default;
}, 1, "edit", false);
RD_8 = GetC(GV("window", ref _ic245[26]), "RenoDraw", ref _ic245[27]);
X_9 = GetC(GV("window", ref _ic245[28]), "House3D", ref _ic245[29]);
if (!(Truthy((((((RD_8 is var _t246 && !Truthy(_t246) ? _t246 : GetC(RD_8, "H", ref _ic245[30])) is var _t247 && !Truthy(_t247) ? _t247 : X_9) is var _t248 && !Truthy(_t248) ? _t248 : GetC(X_9, "ARCH", ref _ic245[31])) is var _t249 && !Truthy(_t249) ? _t249 : GetC(GetC(X_9, "ARCH", ref _ic245[32]), "sign", ref _ic245[33])) is var _t250 && !Truthy(_t250) ? _t250 : GetC(X_9, "SIGNST", ref _ic245[34]))))) {
Call(GV("setTimeout", ref _ic245[35]), V.Undef, boot_251.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS", ref _ic245[36]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic245[37]);
{ V _t252 = K_10;
if (_t252.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t252));
{ V _t253 = Get(_t252, "solid");
solid_11 = _t253; }
{ V _t254 = Get(_t252, "box");
box_12 = _t254; }
{ V _t255 = Get(_t252, "cush");
cush_13 = _t255; }
{ V _t256 = Get(_t252, "cyl");
cyl_14 = _t256; }
{ V _t257 = Get(_t252, "ball");
ball_15 = _t257; }
{ V _t258 = Get(_t252, "slab");
slab_16 = _t258; }
{ V _t259 = Get(_t252, "slabX");
slabX_17 = _t259; }
{ V _t260 = Get(_t252, "arcW");
arcW_18 = _t260; }
{ V _t261 = Get(_t252, "disc");
disc_19 = _t261; }
{ V _t262 = Get(_t252, "pillowY");
pillowY_20 = _t262; }
{ V _t263 = Get(_t252, "pillowZ");
pillowZ_21 = _t263; }
{ V _t264 = Get(_t252, "shade");
shade_22 = _t264; }
{ V _t265 = Get(_t252, "f1");
f1_23 = _t265; } }
N_24 = GetC(RD_8, "N", ref _ic245[38]);
M_25 = GetC(RD_8, "MAP", ref _ic245[39]);
em_26 = GetC(GetC(RD_8, "H", ref _ic245[40]), "em", ref _ic245[41]);
NE_27 = GetC(K_10, "NEON", ref _ic245[42]);
GOLD_28 = ((V)("#e2b14a"));
CH_29 = ((V)("#d5dde2"));
WH_30 = ((V)("#ffffff"));
GL_31 = ((V)("#cfe8f2"));
PI_32 = System.Math.PI;
IRON_33 = ((V)("#3b3c40"));
metal_34 = Fn((V _arrowThis273, int _argc266, V k_272, V _a269, V _a270, V _a271, V[] _rest267) => {
return (SEqS(k_272, "royal") ? GOLD_28 : (SEqS(k_272, "candy") ? ((V)("#e9ecef")) : (SEqS(k_272, "junk") ? ((V)("#7d7f84")) : (SEqS(k_272, "mod") ? ((V)("#2c2d31")) : (SEqS(k_272, "retro") ? CH_29 : IRON_33)))));
}, 1, "", true);
mt_35 = Fn((V _arrowThis281, int _argc274, V o_280, V _a277, V _a278, V _a279, V[] _rest275) => {
return Object_assign(Lit(ref _sh[2], _ln[2], ((V)("metal"))), (o_280 is var _t282 && Truthy(_t282) ? _t282 : NewObj(0).V));
}, 1, "", true);
rep_36 = Fn((V _arrowThis291, int _argc283, V n_289, V f_290, V _a287, V _a288, V[] _rest284) => {
return Array_from(Lit(ref _sh[3], _ln[3], n_289), Fn((V _arrowThis300, int _argc292, V __298, V i_299, V _a296, V _a297, V[] _rest293) => {
return Call(f_290, V.Undef, i_299);
}, 2, "", true));
}, 2, "", true);
an_37 = Fn((V _arrowThis312, int _argc301, V a_307, V v_308, V d_309, V b_310, V[] _rest302) => {
V kt_311 = default;
kt_311 = (_argc301 > 4 ? _rest302[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(a_307).S("\" values=\"").V(v_308).S("\" dur=\"").V(d_309).S("s\"").S((Truthy(kt_311) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kt_311).S("\"").End() : "")).S((Truthy(b_310) ? JsStrBuf.Begin().S(" begin=\"").V(b_310).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
at_38 = Fn((V _arrowThis324, int _argc313, V t_319, V v_320, V d_321, V b_322, V[] _rest314) => {
V kt_323 = default;
kt_323 = (_argc313 > 4 ? _rest314[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(t_319).S("\" values=\"").V(v_320).S("\" dur=\"").V(d_321).S("s\"").S((Truthy(kt_323) ? JsStrBuf.Begin().S(" keyTimes=\"").V(kt_323).S("\"").End() : "")).S((Truthy(b_322) ? JsStrBuf.Begin().S(" begin=\"").V(b_322).S("s\"").End() : "")).S(" repeatCount=\"indefinite\"/>").End()));
}, 5, "", true);
P2_39 = Fn((V _arrowThis332, int _argc325, V q_331, V _a328, V _a329, V _a330, V[] _rest326) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_331, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_331, 1))).End()));
}, 1, "", true);
about_40 = Fn((V _arrowThis342, int _argc333, V q_339, V anim_340, V s_341, V _a338, V[] _rest334) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_39, V.Undef, q_339)).S(")\"><g>").V(anim_340).S("<g transform=\"translate(").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetI(q_339, 0))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetI(q_339, 1))))))).S(")\">").V(s_341).S("</g></g></g>").End()));
}, 3, "", true);
@fixed_41 = Fn((V _arrowThis352, int _argc343, V q_349, V tf_350, V s_351, V _a348, V[] _rest344) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_39, V.Undef, q_349)).S(") ").V(tf_350).S(" translate(").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetI(q_349, 0))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetI(q_349, 1))))))).S(")\">").V(s_351).S("</g>").End()));
}, 3, "", true);
n4_42 = Fn((V _arrowThis360, int _argc353, V v_359, V _a356, V _a357, V _a358, V[] _rest354) => {
return ((V)((Round((ToNum(v_359) * 10000D)) / 10000D)));
}, 1, "", true);
mtx_43 = Fn((V _arrowThis370, int _argc361, V o_367, V a_368, V b_369, V _a366, V[] _rest362) => {
MC[] _mc371 = _mc;
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetI(a_368, 0)) - ToNum(GetI(o_367, 0))))), ((V)((ToNum(GetI(a_368, 1)) - ToNum(GetI(o_367, 1))))), ((V)((ToNum(GetI(b_369, 0)) - ToNum(GetI(o_367, 0))))), ((V)((ToNum(GetI(b_369, 1)) - ToNum(GetI(o_367, 1))))), GetI(o_367, 0), GetI(o_367, 1)), "map", ref _mc371[35], n4_42), "join", ref _mc371[36], ((V)(" ")))).S(")").End()));
}, 3, "", true);
plane_44 = Fn((V _arrowThis381, int _argc372, V p_378, V z_379, V y_380, V _a377, V[] _rest373) => {
return Call(mtx_43, V.Undef, Call(p_378, V.Undef, ((V)(0D)), y_380, z_379), Call(p_378, V.Undef, ((V)(1D)), y_380, z_379), Call(p_378, V.Undef, ((V)(0D)), ((V)((ToNum(y_380) - 1D))), z_379));
}, 3, "", true);
planeH_45 = Fn((V _arrowThis390, int _argc382, V p_388, V y_389, V _a386, V _a387, V[] _rest383) => {
return Call(mtx_43, V.Undef, Call(p_388, V.Undef, ((V)(0D)), y_389, ((V)(0D))), Call(p_388, V.Undef, ((V)(1D)), y_389, ((V)(0D))), Call(p_388, V.Undef, ((V)(0D)), y_389, ((V)(1D))));
}, 2, "", true);
xe_46 = Fn((V _arrowThis398, int _argc391, V s_397, V _a394, V _a395, V _a396, V[] _rest392) => {
MC[] _mc399 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(((V)(ToStrS(s_397))), "replace", ref _mc399[37], NewRegExp(RX6, "&", "g"), ((V)("&amp;"))), "replace", ref _mc399[38], NewRegExp(RX5, "<", "g"), ((V)("&lt;"))), "replace", ref _mc399[39], NewRegExp(RX4, ">", "g"), ((V)("&gt;"))), "replace", ref _mc399[40], NewRegExp(RX3, "\"", "g"), ((V)("&quot;")));
}, 1, "", true);
bob_47 = Fn((V _arrowThis408, int _argc400, V a_406, V d_407, V _a404, V _a405, V[] _rest401) => {
return Call(at_38, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").N((-ToNum(a_406))).S(";0 0").End())), d_407);
}, 2, "", true);
GLOW_48 = ((V)("<filter id=\"gw\" x=\"-40%\" y=\"-80%\" width=\"180%\" height=\"260%\"><feGaussianBlur stdDeviation=\"1.6\" result=\"b\"/><feMerge><feMergeNode in=\"b\"/><feMergeNode in=\"SourceGraphic\"/></feMerge></filter>"));
steam_49 = Fn((V _arrowThis421, int _argc409, V c_415, V x_416, V y_417, V z_418, V[] _rest410) => {
MC[] _mc424 = _mc;
IC[] _ic425 = _ic;
V q_422 = default;
JsStrBuf o_423 = null;
V s_419 = default;
V n_420 = default;
s_419 = (_argc409 > 4 ? _rest410[0] : V.Undef);
n_420 = (_argc409 > 5 ? _rest410[1] : V.Undef);
q_422 = InvokeC(c_415, "p", ref _mc424[41], x_416, y_417, z_418);
o_423 = JsStrBuf.Local(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_39, V.Undef, q_422)).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_415, "k", ref _ic425[43])) * ToNum((s_419 is var _t426 && Truthy(_t426) ? _t426 : ((V)(1D))))))))).S(")\">").End());
{
double i_427 = 0;
i_427 = 0D;
while (true) {
if (!(Lt(((V)(i_427)), (n_420 is var _t429 && Truthy(_t429) ? _t429 : ((V)(3D)))))) break;
double dx_430 = 0;
dx_430 = ((i_427 - ((ToNum((n_420 is var _t431 && Truthy(_t431) ? _t431 : ((V)(3D)))) - 1D) / 2D)) * 4D);
o_423.S("<path d=\"M").N(dx_430).S(" 0q-3 -5 0 -10t0 -10\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.5\" stroke-linecap=\"round\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;0.8;0")), ((V)(2.4)), ((V)(((-i_427) * 0.8))))).V(Call(at_38, V.Undef, ((V)("translate")), ((V)("0 0;0 -9")), ((V)(2.4)), ((V)(((-i_427) * 0.8))))).S("</path>");
i_427++;
}
}
return ((V)(string.Concat(o_423.Str, "</g>")));
return default;
}, 6, "", true);
drip_50 = Fn((V _arrowThis446, int _argc432, V c_438, V x_439, V y0_440, V y1_441, V[] _rest433) => {
MC[] _mc449 = _mc;
IC[] _ic450 = _ic;
V a_447 = default;
V e_448 = default;
V z_442 = default;
V col_443 = default;
V d_444 = default;
V b_445 = default;
z_442 = (_argc432 > 4 ? _rest433[0] : V.Undef);
col_443 = (_argc432 > 5 ? _rest433[1] : V.Undef);
d_444 = (_argc432 > 6 ? _rest433[2] : V.Undef);
b_445 = (_argc432 > 7 ? _rest433[3] : V.Undef);
a_447 = InvokeC(c_438, "p", ref _mc449[42], x_439, y0_440, z_442);
e_448 = InvokeC(c_438, "p", ref _mc449[43], x_439, y1_441, z_442);
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(a_447, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(a_447, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((0.9 * ToNum(GetC(c_438, "k", ref _ic450[44]))))))).S("\" fill=\"").V(col_443).S("\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_447, 1))).S(";").V(Call(f1_23, V.Undef, GetI(e_448, 1))).End())), (d_444 is var _t451 && Truthy(_t451) ? _t451 : ((V)(0.9))), b_445)).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;1;0")), (d_444 is var _t452 && Truthy(_t452) ? _t452 : ((V)(0.9))), b_445)).S("</circle>").End()));
return default;
}, 8, "", true);
spark_51 = Fn((V _arrowThis466, int _argc453, V c_459, V x_460, V y_461, V z_462, V[] _rest454) => {
MC[] _mc467 = _mc;
IC[] _ic468 = _ic;
V s_463 = default;
V b_464 = default;
V col_465 = default;
s_463 = (_argc453 > 4 ? _rest454[0] : V.Undef);
b_464 = (_argc453 > 5 ? _rest454[1] : V.Undef);
col_465 = (_argc453 > 6 ? _rest454[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_39, V.Undef, InvokeC(c_459, "p", ref _mc467[44], x_460, y_461, z_462))).S(") scale(").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(c_459, "k", ref _ic468[45])) * ToNum((s_463 is var _t469 && Truthy(_t469) ? _t469 : ((V)(1D))))))))).S(")\"><path d=\"M0 -4L1 -1L4 0L1 1L0 4L-1 1L-4 0L-1 -1Z\" fill=\"").V((col_465 is var _t470 && Truthy(_t470) ? _t470 : ((V)("#ffffff")))).S("\" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;1;0;0")), ((V)(1.8)), b_464)).S("</path></g>").End()));
}, 7, "", true);
bubbles_52 = Fn((V _arrowThis484, int _argc471, V c_477, V x_478, V y_479, V z_480, V[] _rest472) => {
MC[] _mc500 = _mc;
V w_481 = default;
V n_482 = default;
V col_483 = default;
w_481 = (_argc471 > 4 ? _rest472[0] : V.Undef);
n_482 = (_argc471 > 5 ? _rest472[1] : V.Undef);
col_483 = (_argc471 > 6 ? _rest472[2] : V.Undef);
return InvokeC(Call(rep_36, V.Undef, n_482, Fn((V _arrowThis492, int _argc485, V i_491, V _a488, V _a489, V _a490, V[] _rest486) => {
MC[] _mc497 = _mc;
IC[] _ic498 = _ic;
V q_493 = default;
V r_494 = default;
V d_495 = default;
V b_496 = default;
q_493 = InvokeC(c_477, "p", ref _mc497[45], Add(x_478, ((V)((((((ToNum(i_491) * 37D) % 100D) / 100D) - 0.5) * ToNum(w_481))))), y_479, z_480);
r_494 = Call(f1_23, V.Undef, ((V)(((1D + ((ToNum(i_491) % 3D) * 0.6)) * ToNum(GetC(c_477, "k", ref _ic498[46]))))));
d_495 = InvokeC(((V)((1.6 + ((ToNum(i_491) % 4D) * 0.3)))), "toFixed", ref _mc497[46], ((V)(1D)));
b_496 = InvokeC(((V)(((-ToNum(i_491)) * 0.37))), "toFixed", ref _mc497[47], ((V)(2D)));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(q_493, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_493, 1))).S("\" r=\"").V(r_494).S("\" fill=\"none\" stroke=\"").V((col_483 is var _t499 && Truthy(_t499) ? _t499 : ((V)("#ffffff")))).S("\" stroke-width=\"0.7\">").V(Call(an_37, V.Undef, ((V)("cy")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_493, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(q_493, 1)) - (22D * ToNum(GetC(c_477, "k", ref _ic498[47])))))))).End())), d_495, b_496)).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;1;0")), d_495, b_496)).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _mc500[48], ((V)("")));
}, 7, "", true);
plate_53 = Fn((V _arrowThis513, int _argc501, V x_507, V y_508, V z_509, V r_510, V[] _rest502) => {
V col_511 = default;
V o_512 = default;
col_511 = (_argc501 > 4 ? _rest502[0] : V.Undef);
o_512 = (_argc501 > 5 ? _rest502[1] : V.Undef);
return Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[4], _ln[4], ((V)("x")), ((V)("el")), Arr(z_509, y_508), r_510, r_510, ((V)(16D)), Arr(Arr(((V)((ToNum(x_507) - 0.7))), ((V)(0D))), Arr(Add(x_507, ((V)(0.7))), ((V)(0D)))), col_511, ((V)("cer"))), (o_512 is var _t514 && Truthy(_t514) ? _t514 : NewObj(0).V)));
}, 6, "", true);
hash_54 = Fn((V _arrowThis522, int _argc515, V s_521, V _a518, V _a519, V _a520, V[] _rest516) => {
MC[] _mc526 = _mc;
double h_523 = 0;
h_523 = 7D;
{
foreach (V _k524 in new JsIter(((V)(ToStrS(s_521))))) {
V ch_525 = default;
ch_525 = _k524;
h_523 = ((double)(ToInt32(ToNum(Add(((V)((h_523 * 31D))), InvokeC(ch_525, "charCodeAt", ref _mc526[49], ((V)(0D)))))) | ToInt32(0D)));
}
}
return ((V)(System.Math.Abs(h_523)));
return default;
}, 1, "", true);
rng_55 = Fn((V _arrowThis534, int _argc527, V s_533, V _a530, V _a531, V _a532, V[] _rest528) => {
V h_535 = default;
h_535 = (Call(hash_54, V.Undef, s_533) is var _t536 && Truthy(_t536) ? _t536 : ((V)(1D)));
return Fn((V _arrowThis543, int _argc537, V _a539, V _a540, V _a541, V _a542, V[] _rest538) => {
h_535 = ((V)(((double)(ToInt32(((ToNum(h_535) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_535)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
SetC(N_24, "rsofa", Fn((V _arrowThis551, int _argc544, V S_550, V _a547, V _a548, V _a549, V[] _rest545) => {
MC[] _mc574 = _mc;
IC[] _ic573 = _ic;
V nm_552 = default;
V k_553 = default;
V v_554 = default;
V shp_555 = default;
V n_556 = default;
V fl_557 = default;
V met_558 = default;
double SW_559 = 0;
double AW_560 = 0;
double Dp_561 = 0;
double ext_562 = 0;
double by_563 = 0;
V wing_564 = default;
V anim_565 = default;
V pad_566 = default;
V cols_567 = default;
double Wd_568 = 0;
V xs_569 = default;
V eL_570 = default;
V eR_571 = default;
V seats_572 = default;
nm_552 = GetC(S_550, "nm", ref _ic573[48]);
k_553 = GetC(S_550, "k", ref _ic573[49]);
v_554 = GetC(S_550, "v", ref _ic573[50]);
shp_555 = (GetC(S_550, "shape", ref _ic573[51]) is var _t578 && Truthy(_t578) ? _t578 : ((V)((Truthy(((SEqS(v_554, "L") ? V.True : V.False) is var _t577 && Truthy(_t577) ? _t577 : InvokeC(NewRegExp(RX9, "l-shaped|sectional|banquette", ""), "test", ref _mc574[52], nm_552))) ? "L" : (Truthy(((SEqS(v_554, "U") ? V.True : V.False) is var _t576 && Truthy(_t576) ? _t576 : InvokeC(NewRegExp(RX8, "horseshoe|u-shaped|booth", ""), "test", ref _mc574[51], nm_552))) ? "U" : (Truthy(((SEqS(v_554, "pit") ? V.True : V.False) is var _t575 && Truthy(_t575) ? _t575 : InvokeC(NewRegExp(RX7, "pit sofa|curved|conversation", ""), "test", ref _mc574[50], nm_552))) ? "pit" : ""))))));
n_556 = (GetC(S_550, "n", ref _ic573[52]) is var _t579 && Truthy(_t579) ? _t579 : ((V)((SEqS(v_554, "1") ? 1D : (Truthy(InvokeC(NewRegExp(RX10, "two-seater|loveseat|2-seat|pair|bench", ""), "test", ref _mc574[53], nm_552)) ? 2D : (SEqS(shp_555, "L") ? 4D : (Truthy(shp_555) ? 5D : 3D)))))));
if (SEqN(n_556, 1D)) {
shp_555 = ((V)(""));
}
if ((SEqS(shp_555, "L") && LtN(n_556, 3D))) {
n_556 = ((V)(3D));
}
if ((SEqS(shp_555, "U") && LtN(n_556, 4D))) {
n_556 = ((V)(4D));
}
fl_557 = (GetC(S_550, "float", ref _ic573[53]) is var _t580 && Truthy(_t580) ? _t580 : InvokeC(NewRegExp(RX11, "levitat|floating|anti-grav|zero-g|hover", ""), "test", ref _mc574[54], nm_552));
met_558 = Call(metal_34, V.Undef, k_553);
SW_559 = 58D;
AW_560 = (SEqN(n_556, 1D) ? 18D : 20D);
Dp_561 = 88D;
ext_562 = 62D;
by_563 = (9D + (Truthy(fl_557) ? 14D : 0D));
wing_564 = InvokeC(NewRegExp(RX12, "wingback|throne", ""), "test", ref _mc574[55], nm_552);
anim_565 = (Truthy(fl_557) ? Call(bob_47, V.Undef, ((V)(5D)), ((V)(3.2))) : ((V)("")));
pad_566 = (Truthy(fl_557) ? Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D))) : V.Null);
if (SEqS(shp_555, "pit")) {
double R0_581 = 0;
double Rz_582 = 0;
double a0_583 = 0;
double a1_584 = 0;
double zc_585 = 0;
V sp_586 = default;
R0_581 = (30D + (ToNum(n_556) * 16D));
Rz_582 = (R0_581 * 0.75);
a0_583 = (PI_32 * 1.02);
a1_584 = (PI_32 * 1.98);
zc_585 = (R0_581 * 0.35);
sp_586 = Call(rep_36, V.Undef, n_556, Fn((V _arrowThis594, int _argc587, V i_593, V _a590, V _a591, V _a592, V[] _rest588) => {
double a_595 = 0;
a_595 = (a0_583 + (((a1_584 - a0_583) * ToNum(Add(i_593, ((V)(0.5))))) / ToNum(n_556)));
return Lit(ref _sh[5], _ln[5], ((V)((FdLibm.Cos(a_595) * (R0_581 - 30D)))), ((V)((zc_585 + (FdLibm.Sin(a_595) * (Rz_582 - 30D))))), ((V)(a_595)));
return default;
}, 1, "", true));
return Lit(ref _sh[14], _ln[14], ((V)(((R0_581 * 2D) + 10D))), ((V)((Rz_582 * 2D))), ((V)("sit")), InvokeC(sp_586, "map", ref _mc574[56], Fn((V _arrowThis603, int _argc596, V s_602, V _a599, V _a600, V _a601, V[] _rest597) => {
IC[] _ic604 = _ic;
return Lit(ref _sh[6], _ln[6], GetC(s_602, "x", ref _ic604[54]), GetC(s_602, "z", ref _ic604[55]), ((V)((by_563 + 30D))));
}, 1, "", true)), anim_565, pad_566, Fn((V _arrowThis612, int _argc605, V P_611, V _a608, V _a609, V _a610, V[] _rest606) => {
MC[] _mc614 = _mc;
IC[] _ic625 = _ic;
V o_613 = default;
o_613 = Arr();
if (Truthy(fl_557)) {
PushC(o_613, ref _mc614[57], Call(cyl_14, V.Undef, ((V)(0D)), ((V)((by_563 - 7D))), ((V)((zc_585 - (Rz_582 * 0.4)))), ((V)((R0_581 * 0.7))), ((V)(2D)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[7], _ln[7], ((V)((Rz_582 * 0.4))), ((V)(0.5)), ((V)(20D))))));
} else {
Call(rep_36, V.Undef, Add(n_556, ((V)(1D))), Fn((V _arrowThis622, int _argc615, V i_621, V _a618, V _a619, V _a620, V[] _rest616) => {
MC[] _mc624 = _mc;
double a_623 = 0;
a_623 = (a0_583 + (((a1_584 - a0_583) * ToNum(i_621)) / ToNum(n_556)));
PushC(o_613, ref _mc624[58], Call(cyl_14, V.Undef, ((V)((FdLibm.Cos(a_623) * (R0_581 - 20D)))), ((V)(0D)), ((V)((zc_585 + (FdLibm.Sin(a_623) * (Rz_582 - 20D))))), ((V)(2.6)), ((V)(by_563)), met_558, Call(mt_35, V.Undef, Lit(ref _sh[8], _ln[8], ((V)(8D))))));
return default;
}, 1, "", true));
}
InvokeC(o_613, "push", ref _mc614[59], Call(arcW_18, V.Undef, ((V)(0D)), ((V)((by_563 - 3D))), ((V)(zc_585)), ((V)((R0_581 - 2D))), ((V)((Rz_582 - 2D))), ((V)(54D)), ((V)(3D)), ((V)(a0_583)), ((V)(a1_584)), met_558, Call(mt_35, V.Undef, Lit(ref _sh[9], _ln[9], ((V)(18D))))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(by_563)), ((V)(zc_585)), ((V)(R0_581)), ((V)(Rz_582)), ((V)(58D)), ((V)(15D)), ((V)(a0_583)), ((V)(a1_584)), GetC(P_611, "aD", ref _ic625[56]), Lit(ref _sh[10], _ln[10], ((V)(18D)), ((V)(1D)), ((V)("fab")))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)((by_563 + 12D))), ((V)(zc_585)), ((V)((R0_581 + 2D))), ((V)((Rz_582 + 2D))), ((V)(14D)), ((V)(46D)), ((V)(a0_583)), ((V)(a1_584)), GetC(P_611, "a", ref _ic625[57]), Lit(ref _sh[11], _ln[11], ((V)(18D)), ((V)(1D)), ((V)("fab")))));
InvokeC(sp_586, "forEach", ref _mc614[61], Fn((V _arrowThis633, int _argc626, V s_632, V _a629, V _a630, V _a631, V[] _rest627) => {
MC[] _mc635 = _mc;
IC[] _ic634 = _ic;
return PushC(o_613, ref _mc635[60], Call(pillowY_20, V.Undef, GetC(s_632, "x", ref _ic634[58]), ((V)((by_563 + 14D))), GetC(s_632, "z", ref _ic634[59]), ((V)(50D)), ((V)(16D)), ((V)(44D)), GetC(P_611, "aL", ref _ic634[60]), Lit(ref _sh[12], _ln[12], Add(GetC(s_632, "a", ref _ic634[61]), ((V)((PI_32 / 2D)))))));
}, 1, "", true));
InvokeC(Arr(((V)(a0_583)), ((V)(a1_584))), "forEach", ref _mc614[63], Fn((V _arrowThis643, int _argc636, V a_642, V _a639, V _a640, V _a641, V[] _rest637) => {
MC[] _mc645 = _mc;
IC[] _ic644 = _ic;
return PushC(o_613, ref _mc645[62], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(ToNum(a_642)) * (R0_581 - 26D)))), ((V)((by_563 + 4D))), ((V)((zc_585 + (FdLibm.Sin(ToNum(a_642)) * (Rz_582 - 26D))))), ((V)(15D)), GetC(P_611, "a", ref _ic644[62]), Lit(ref _sh[13], _ln[13], ((V)(6D)), ((V)(14D)), ((V)(1D)), ((V)(0D)))));
}, 1, "", true));
return o_613;
return default;
}, 1, "build", true));
}
cols_567 = (SEqS(shp_555, "L") ? ((V)((ToNum(n_556) - 1D))) : (SEqS(shp_555, "U") ? ((V)((ToNum(n_556) - 2D))) : n_556));
Wd_568 = ((ToNum(cols_567) * SW_559) + (AW_560 * 2D));
xs_569 = Call(rep_36, V.Undef, cols_567, Fn((V _arrowThis653, int _argc646, V i_652, V _a649, V _a650, V _a651, V[] _rest647) => {
return ((V)(((((-Wd_568) / 2D) + AW_560) + (SW_559 * ToNum(Add(i_652, ((V)(0.5))))))));
}, 1, "", true));
eL_570 = ((SEqS(shp_555, "L") || SEqS(shp_555, "U")) ? V.True : V.False);
eR_571 = (SEqS(shp_555, "U") ? V.True : V.False);
seats_572 = InvokeC(xs_569, "map", ref _mc574[64], Fn((V _arrowThis661, int _argc654, V x_660, V _a657, V _a658, V _a659, V[] _rest655) => {
return Lit(ref _sh[15], _ln[15], x_660, ((V)(6D)), ((V)((by_563 + 30D))));
}, 1, "", true));
if (Truthy(eL_570)) {
PushC(seats_572, ref _mc574[65], Lit(ref _sh[16], _ln[16], GetI(xs_569, 0), ((V)((((Dp_561 / 2D) + (ext_562 / 2D)) - 2D))), ((V)((by_563 + 30D)))));
}
if (Truthy(eR_571)) {
PushC(seats_572, ref _mc574[66], Lit(ref _sh[17], _ln[17], GetIdx(xs_569, (ToNum(cols_567) - 1D)), ((V)((((Dp_561 / 2D) + (ext_562 / 2D)) - 2D))), ((V)((by_563 + 30D)))));
}
return Lit(ref _sh[31], _ln[31], ((V)(Wd_568)), ((V)((Dp_561 + (Truthy(eL_570) ? ext_562 : 0D)))), ((V)("sit")), seats_572, anim_565, pad_566, Fn((V _arrowThis669, int _argc662, V P_668, V _a665, V _a666, V _a667, V[] _rest663) => {
MC[] _mc678 = _mc;
IC[] _ic677 = _ic;
V o_670 = default;
V fab_671 = default;
V fL_672 = default;
V fD_673 = default;
V tuft_674 = default;
double bh_675 = 0;
double bz_676 = 0;
o_670 = Arr();
fab_671 = GetC(P_668, "a", ref _ic677[63]);
fL_672 = GetC(P_668, "aL", ref _ic677[64]);
fD_673 = GetC(P_668, "aD", ref _ic677[65]);
tuft_674 = (((SEqS(k_553, "royal") || SEqS(k_553, "cot")) ? V.True : V.False) is var _t679 && Truthy(_t679) ? _t679 : InvokeC(NewRegExp(RX13, "tufted|chesterfield|wingback", ""), "test", ref _mc678[67], nm_552));
if (!(Truthy(fl_557))) {
double lx_680 = 0;
double lz_681 = 0;
V L_682 = default;
lx_680 = ((Wd_568 / 2D) - 7D);
lz_681 = ((Dp_561 / 2D) - 9D);
L_682 = Arr(Arr(((V)((-lx_680))), ((V)((-lz_681)))), Arr(((V)(lx_680)), ((V)((-lz_681)))), Arr(((V)((-lx_680))), ((V)(lz_681))), Arr(((V)(lx_680)), ((V)(lz_681))));
if (Truthy(eL_570)) {
PushC(L_682, ref _mc678[68], Arr(((V)((-lx_680))), ((V)((lz_681 + ext_562)))));
}
if (Truthy(eR_571)) {
PushC(L_682, ref _mc678[69], Arr(((V)(lx_680)), ((V)((lz_681 + ext_562)))));
}
if ((Wd_568 > 200D)) {
InvokeC(L_682, "push", ref _mc678[70], Arr(((V)(0D)), ((V)((-lz_681)))), Arr(((V)(0D)), ((V)(lz_681))));
}
InvokeC(L_682, "forEach", ref _mc678[72], Fn((V _arrowThis694, int _argc683, V _a685, V _a686, V _a687, V _a688, V[] _rest684) => {
MC[] _mc695 = _mc;
V x_691 = default;
V z_693 = default;
{ V _t689 = ListOf(_a685);
{ V _t690 = GetIdx(_t689, 0D);
x_691 = _t690; }
{ V _t692 = GetIdx(_t689, 1D);
z_693 = _t692; }
}
return PushC(o_670, ref _mc695[71], (SEqS(k_553, "royal") ? Call(ball_15, V.Undef, x_691, ((V)(0D)), z_693, ((V)(4.4)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[18], _ln[18], ((V)(4D)), ((V)(10D))))) : Call(cyl_14, V.Undef, x_691, ((V)(0D)), z_693, ((V)(2.6)), ((V)((by_563 - 1D))), met_558, Call(mt_35, V.Undef, Lit(ref _sh[19], _ln[19], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.65))), Arr(((V)((by_563 - 1D))), ((V)(0D)), ((V)(1.1)))))))));
}, 1, "", true));
} else {
PushC(o_670, ref _mc678[73], Call(cyl_14, V.Undef, ((V)(0D)), ((V)((by_563 - 7D))), ((V)(0D)), ((V)(((Wd_568 / 2D) - 16D))), ((V)(2D)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[20], _ln[20], ((V)(((Dp_561 / 2D) - 14D))), ((V)(0.55)), ((V)(20D))))));
}
InvokeC(o_670, "push", ref _mc678[74], Call(box_12, V.Undef, ((V)(0D)), ((V)((by_563 - 3D))), ((V)(0D)), ((V)((Wd_568 - 4D))), ((V)(3D)), ((V)((Dp_561 - 4D))), met_558, Call(mt_35, V.Undef, Lit(ref _sh[21], _ln[21], ((V)(5D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(by_563)), ((V)(0D)), ((V)((Wd_568 - 6D))), ((V)(15D)), ((V)((Dp_561 - 6D))), fD_673, Lit(ref _sh[22], _ln[22], ((V)(12D)), ((V)(4D)), ((V)("fab")))));
InvokeC(InvokeC(Arr((eL_570 is var _t707 && !Truthy(_t707) ? _t707 : ((V)((-1D)))), (eR_571 is var _t708 && !Truthy(_t708) ? _t708 : ((V)(1D)))), "filter", ref _mc678[76], GV("Boolean", ref _ic677[66])), "forEach", ref _mc678[77], Fn((V _arrowThis703, int _argc696, V sg_702, V _a699, V _a700, V _a701, V[] _rest697) => {
MC[] _mc706 = _mc;
double xc_704 = 0;
double zc_705 = 0;
xc_704 = (ToNum(sg_702) * ((Wd_568 / 2D) - ((AW_560 + SW_559) / 2D)));
zc_705 = (((Dp_561 / 2D) + (ext_562 / 2D)) - 6D);
InvokeC(o_670, "push", ref _mc706[75], Call(box_12, V.Undef, ((V)(xc_704)), ((V)((by_563 - 3D))), ((V)(zc_705)), ((V)(((AW_560 + SW_559) - 4D))), ((V)(3D)), ((V)((ext_562 + 6D))), met_558, Call(mt_35, V.Undef, Lit(ref _sh[23], _ln[23], ((V)(4D))))), Call(box_12, V.Undef, ((V)(xc_704)), ((V)(by_563)), ((V)(zc_705)), ((V)(((AW_560 + SW_559) - 6D))), ((V)(15D)), ((V)((ext_562 + 6D))), fD_673, Lit(ref _sh[24], _ln[24], ((V)(10D)), ((V)(4D)), ((V)("fab")))), Call(pillowY_20, V.Undef, ((V)((ToNum(sg_702) * (((Wd_568 / 2D) - AW_560) - (SW_559 / 2D))))), ((V)((by_563 + 14D))), ((V)((((Dp_561 / 2D) + (ext_562 / 2D)) - 3D))), ((V)((SW_559 - 3D))), ((V)(16D)), ((V)((ext_562 - 4D))), fL_672));
return default;
}, 1, "", true));
InvokeC(xs_569, "forEach", ref _mc678[79], Fn((V _arrowThis716, int _argc709, V x_715, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc717 = _mc;
return PushC(o_670, ref _mc717[78], Call(pillowY_20, V.Undef, x_715, ((V)((by_563 + 14D))), ((V)(6D)), ((V)((SW_559 - 3D))), ((V)(16D)), ((V)((Dp_561 - 32D))), fL_672));
}, 1, "", true));
bh_675 = (Truthy(wing_564) ? 62D : (SEqS(k_553, "mod") ? 40D : 48D));
bz_676 = (((-Dp_561) / 2D) + 8D);
PushC(o_670, ref _mc678[80], Call(slab_16, V.Undef, ((V)(0D)), ((V)((by_563 + 12D))), ((V)(bz_676)), ((V)(((Wd_568 - (AW_560 * 2D)) + 8D))), ((V)(bh_675)), ((V)(14D)), fab_671, Lit(ref _sh[25], _ln[25], ((V)((SEqS(k_553, "mod") ? 8D : 16D))), ((V)(1D)), ((V)("fab")))));
InvokeC(xs_569, "forEach", ref _mc678[84], Fn((V _arrowThis725, int _argc718, V x_724, V _a721, V _a722, V _a723, V[] _rest719) => {
MC[] _mc726 = _mc;
PushC(o_670, ref _mc726[81], Call(pillowZ_21, V.Undef, x_724, ((V)((by_563 + 26D))), ((V)((bz_676 + 12D))), ((V)((SW_559 - 4D))), ((V)((bh_675 - 12D))), ((V)(12D)), fL_672));
if (Truthy(tuft_674)) {
InvokeC(Arr(((V)((-14D))), ((V)(0D)), ((V)(14D))), "forEach", ref _mc726[83], Fn((V _arrowThis734, int _argc727, V t_733, V _a730, V _a731, V _a732, V[] _rest728) => {
MC[] _mc735 = _mc;
return PushC(o_670, ref _mc735[82], Call(ball_15, V.Undef, Add(x_724, t_733), ((V)(((by_563 + 26D) + ((bh_675 - 12D) * 0.55)))), ((V)((bz_676 + 18.2))), ((V)(1.7)), (SEqS(k_553, "royal") ? GOLD_28 : Call(shade_22, V.Undef, fab_671, ((V)(0.7)))), Call(mt_35, V.Undef, Lit(ref _sh[26], _ln[26], ((V)(3D)), ((V)(8D))))));
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc678[87], Fn((V _arrowThis743, int _argc736, V sg_742, V _a739, V _a740, V _a741, V[] _rest737) => {
MC[] _mc749 = _mc;
V e_744 = default;
double z0_745 = 0;
double z1_746 = 0;
double x_747 = 0;
double ah_748 = 0;
e_744 = (LtN(sg_742, 0D) ? eL_570 : eR_571);
z0_745 = (((-Dp_561) / 2D) + 3D);
z1_746 = (((Dp_561 / 2D) - 3D) + (Truthy(e_744) ? ext_562 : 0D));
x_747 = (ToNum(sg_742) * ((Wd_568 / 2D) - (AW_560 / 2D)));
ah_748 = (Truthy(wing_564) ? 40D : 32D);
InvokeC(o_670, "push", ref _mc749[85], Call(box_12, V.Undef, ((V)(x_747)), ((V)(by_563)), ((V)(((z0_745 + z1_746) / 2D))), ((V)(AW_560)), ((V)(ah_748)), ((V)((z1_746 - z0_745))), fab_671, Lit(ref _sh[27], _ln[27], ((V)(7D)), ((V)(1D)), ((V)("fab")))), Call(solid_11, V.Undef, Lit(ref _sh[28], _ln[28], ((V)("z")), ((V)("el")), Arr(((V)(x_747)), ((V)((by_563 + ah_748)))), ((V)(((AW_560 / 2D) + 2.5))), ((V)(7D)), ((V)(14D)), Arr(Arr(((V)(z0_745)), ((V)(2.5)), ((V)(0.85))), Arr(((V)((z0_745 + 2.5))), ((V)(0D))), Arr(((V)((z1_746 - 2.5))), ((V)(0D))), Arr(((V)(z1_746)), ((V)(2.5)), ((V)(0.85)))), fab_671, ((V)(1D)))), Call(disc_19, V.Undef, ((V)(x_747)), ((V)((by_563 + (ah_748 * 0.5)))), ((V)((z1_746 + 0.2))), ((V)(((AW_560 / 2D) - 2.5))), ((V)(1.4)), met_558, Call(mt_35, V.Undef)));
if (Truthy(wing_564)) {
PushC(o_670, ref _mc749[86], Call(slab_16, V.Undef, ((V)(x_747)), ((V)(((by_563 + ah_748) + 4D))), ((V)((bz_676 + 10D))), ((V)((AW_560 + 2D))), ((V)(26D)), ((V)(16D)), fab_671, Lit(ref _sh[29], _ln[29], ((V)(12D)), ((V)(1D)))));
}
return default;
}, 1, "", true));
PushC(o_670, ref _mc678[88], Call(slabX_17, V.Undef, ((V)(0D)), ((V)((by_563 + 1D))), ((V)(((Dp_561 / 2D) - 2.2))), ((V)((Wd_568 - 10D))), ((V)(2D)), ((V)(1.6)), met_558, Call(mt_35, V.Undef, Lit(ref _sh[30], _ln[30], ((V)(1D))))));
return o_670;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic245[67]);
SetC(N_24, "luxSofa", Fn((V _arrowThis757, int _argc750, V S_756, V _a753, V _a754, V _a755, V[] _rest751) => {
MC[] _mc796 = _mc;
IC[] _ic775 = _ic;
V n_758 = default;
V st_759 = default;
V gold_760 = default;
V legc_761 = default;
double SW_762 = 0;
double AW_763 = 0;
double Dp_764 = 0;
double Wd_765 = 0;
double by_766 = 0;
V xs_767 = default;
double ah_768 = 0;
double bh_769 = 0;
double bz_770 = 0;
V brass_771 = default;
double cz_772 = 0;
double cd_773 = 0;
double cf_774 = 0;
n_758 = (GetC(S_756, "n", ref _ic775[68]) is var _t776 && Truthy(_t776) ? _t776 : ((V)(3D)));
st_759 = (GetC(S_756, "st", ref _ic775[69]) is var _t777 && Truthy(_t777) ? _t777 : ((V)("chester")));
gold_760 = (!(!(Truthy(GetC(S_756, "gold", ref _ic775[70])))) ? V.True : V.False);
legc_761 = (Truthy(gold_760) ? GOLD_28 : (GetC(S_756, "wood", ref _ic775[71]) is var _t778 && Truthy(_t778) ? _t778 : ((V)("#4a2c1a"))));
SW_762 = 56D;
AW_763 = 24D;
Dp_764 = 88D;
Wd_765 = ((ToNum(n_758) * SW_762) + (AW_763 * 2D));
by_766 = 16D;
xs_767 = Call(rep_36, V.Undef, n_758, Fn((V _arrowThis786, int _argc779, V i_785, V _a782, V _a783, V _a784, V[] _rest780) => {
return ((V)(((((-Wd_765) / 2D) + AW_763) + (SW_762 * ToNum(Add(i_785, ((V)(0.5))))))));
}, 1, "", true));
ah_768 = (SEqS(st_759, "chester") ? 40D : 30D);
bh_769 = (SEqS(st_759, "chester") ? 40D : 54D);
bz_770 = (((-Dp_764) / 2D) + 9D);
brass_771 = (gold_760 is var _t787 && Truthy(_t787) ? _t787 : GetC(S_756, "brass", ref _ic775[72]));
cz_772 = 8D;
cd_773 = (Dp_764 - 34D);
cf_774 = (cz_772 + (cd_773 / 2D));
return Lit(ref _sh[89], _ln[89], ((V)((Wd_765 + 8D))), ((V)(Dp_764)), ((V)("sit")), InvokeC(xs_767, "map", ref _mc796[89], Fn((V _arrowThis795, int _argc788, V x_794, V _a791, V _a792, V _a793, V[] _rest789) => {
return Lit(ref _sh[32], _ln[32], x_794, ((V)(8D)), ((V)((by_766 + 30D))));
}, 1, "", true)), Fn((V _arrowThis804, int _argc797, V P_803, V _a800, V _a801, V _a802, V[] _rest798) => {
MC[] _mc815 = _mc;
IC[] _ic814 = _ic;
V o_805 = default;
V fab_806 = default;
V fL_807 = default;
V fD_808 = default;
V pip_809 = default;
V plc_810 = default;
V lm_811 = default;
V pil_812 = default;
V thr_813 = default;
o_805 = Arr();
fab_806 = GetC(P_803, "a", ref _ic814[73]);
fL_807 = Call(shade_22, V.Undef, fab_806, ((V)(1.07)));
fD_808 = Call(shade_22, V.Undef, fab_806, ((V)(0.82)));
pip_809 = (Truthy(brass_771) ? GOLD_28 : Call(shade_22, V.Undef, fab_806, ((V)(0.68))));
plc_810 = GetC(S_756, "plinth", ref _ic814[74]);
lm_811 = (Truthy(gold_760) ? Call(mt_35, V.Undef, Lit(ref _sh[33], _ln[33], ((V)(3D)), ((V)(8D)))) : Lit(ref _sh[34], _ln[34], ((V)(3D)), ((V)(8D)), ((V)("wood"))));
pil_812 = (GetC(S_756, "pil", ref _ic814[75]) is var _t816 && Truthy(_t816) ? _t816 : ((V)((Truthy(InvokeC(NewRegExp(RX14, "^#(e|f|d)", "i"), "test", ref _mc815[90], fab_806)) ? "#8a6a48" : "#e9d9b0"))));
thr_813 = ((V)((Truthy(InvokeC(NewRegExp(RX15, "^#(e|f)", "i"), "test", ref _mc815[91], fab_806)) ? "#6b4426" : "#efe4cc")));
if (Truthy(plc_810)) {
V R_817 = default;
InvokeC(o_805, "push", ref _mc815[92], Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((Wd_765 - 8D))), ((V)((by_766 - 2D))), ((V)((Dp_764 - 10D))), plc_810, Lit(ref _sh[35], _ln[35], ((V)(3D)), ((V)("cer")))), Call(box_12, V.Undef, ((V)(0D)), ((V)((by_766 - 2.4))), ((V)(0D)), ((V)((Wd_765 - 7D))), ((V)(1.2)), ((V)((Dp_764 - 9D))), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[36], _ln[36], ((V)(3D))))));
R_817 = Call(rng_55, V.Undef, GetC(S_756, "nm", ref _ic814[76]));
Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis824, int _argc818, V _a820, V _a821, V _a822, V _a823, V[] _rest819) => {
MC[] _mc825 = _mc;
return PushC(o_805, ref _mc825[93], Call(box_12, V.Undef, ((V)(((ToNum(Call(R_817, V.Undef)) - 0.5) * (Wd_765 - 30D)))), ((V)(((by_766 - 6D) - (ToNum(Call(R_817, V.Undef)) * 6D)))), ((V)(((Dp_764 / 2D) - 4.9))), ((V)((18D + (ToNum(Call(R_817, V.Undef)) * 20D)))), ((V)(0.6)), ((V)(0.2)), ((V)("#c9b98a")), Lit(ref _sh[37], _ln[37], ((V)(0D)), ((V)(1D)))));
}, 0, "", true));
} else {
double lx_826 = 0;
double lz_827 = 0;
V L_828 = default;
double nb_829 = 0;
lx_826 = ((Wd_765 / 2D) - 9D);
lz_827 = ((Dp_764 / 2D) - 11D);
L_828 = Arr(Arr(((V)((-lx_826))), ((V)((-lz_827)))), Arr(((V)(lx_826)), ((V)((-lz_827)))), Arr(((V)((-lx_826))), ((V)(lz_827))), Arr(((V)(lx_826)), ((V)(lz_827))));
if (GeN(n_758, 4D)) {
InvokeC(L_828, "push", ref _mc815[94], Arr(((V)(0D)), ((V)(lz_827))), Arr(((V)(0D)), ((V)((-lz_827)))));
}
InvokeC(L_828, "forEach", ref _mc815[96], Fn((V _arrowThis841, int _argc830, V _a832, V _a833, V _a834, V _a835, V[] _rest831) => {
MC[] _mc842 = _mc;
V x_838 = default;
V z_840 = default;
{ V _t836 = ListOf(_a832);
{ V _t837 = GetIdx(_t836, 0D);
x_838 = _t837; }
{ V _t839 = GetIdx(_t836, 1D);
z_840 = _t839; }
}
return InvokeC(o_805, "push", ref _mc842[95], Call(ball_15, V.Undef, x_838, ((V)(2.4)), z_840, ((V)(3.6)), legc_761, (Truthy(gold_760) ? Call(mt_35, V.Undef, Lit(ref _sh[38], _ln[38], ((V)(4D)), ((V)(10D)))) : Lit(ref _sh[39], _ln[39], ((V)(4D)), ((V)(10D)), ((V)("wood"))))), Call(cyl_14, V.Undef, x_838, ((V)(4D)), z_840, ((V)(3D)), ((V)((by_766 - 8D))), legc_761, Object_assign(Lit(ref _sh[40], _ln[40], ((V)(10D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)(((by_766 - 8D) * 0.5))), ((V)(0D)), ((V)(1.15))), Arr(((V)((by_766 - 8D))), ((V)(0D)), ((V)(0.8))))), (Truthy(gold_760) ? Lit(ref _sh[41], _ln[41], ((V)("metal"))) : Lit(ref _sh[42], _ln[42], ((V)("wood")))))), Call(cyl_14, V.Undef, x_838, ((V)(0D)), z_840, ((V)(2.6)), ((V)(1.4)), (Truthy(brass_771) ? GOLD_28 : ((V)("#2a1a10"))), Call(mt_35, V.Undef, Lit(ref _sh[43], _ln[43], ((V)(8D))))));
}, 1, "", true));
PushC(o_805, ref _mc815[97], Call(box_12, V.Undef, ((V)(0D)), ((V)((by_766 - 6D))), ((V)(0D)), ((V)((Wd_765 - 6D))), ((V)(5D)), ((V)((Dp_764 - 8D))), legc_761, (Truthy(gold_760) ? Call(mt_35, V.Undef, Lit(ref _sh[44], _ln[44], ((V)(3D)))) : Lit(ref _sh[45], _ln[45], ((V)(3D)), ((V)("wood"))))));
nb_829 = System.Math.Floor(((Wd_765 - 16D) / 7D));
Call(rep_36, V.Undef, ((V)(nb_829)), Fn((V _arrowThis850, int _argc843, V i_849, V _a846, V _a847, V _a848, V[] _rest844) => {
MC[] _mc851 = _mc;
return PushC(o_805, ref _mc851[98], Call(ball_15, V.Undef, ((V)(((((-Wd_765) / 2D) + 8D) + ((ToNum(Add(i_849, ((V)(0.5)))) * (Wd_765 - 16D)) / nb_829)))), ((V)((by_766 - 4.8))), ((V)(((Dp_764 / 2D) - 3.6))), ((V)(1.3)), (Truthy(gold_760) ? GOLD_28 : Call(shade_22, V.Undef, legc_761, ((V)(1.25)))), Object_assign(Lit(ref _sh[46], _ln[46], ((V)(0.6)), ((V)(1D))), lm_811)));
}, 1, "", true));
PushC(o_805, ref _mc815[99], Call(ball_15, V.Undef, ((V)(0D)), ((V)((by_766 - 5D))), ((V)(((Dp_764 / 2D) - 3.2))), ((V)(4.2)), (Truthy(gold_760) ? GOLD_28 : Call(shade_22, V.Undef, legc_761, ((V)(1.2)))), Object_assign(Lit(ref _sh[47], _ln[47], ((V)(0.7)), ((V)(0.5))), lm_811)));
if (Truthy(gold_760)) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc815[101], Fn((V _arrowThis859, int _argc852, V sg_858, V _a855, V _a856, V _a857, V[] _rest853) => {
MC[] _mc860 = _mc;
return PushC(o_805, ref _mc860[100], Call(ball_15, V.Undef, ((V)((ToNum(sg_858) * 14D))), ((V)((by_766 - 5D))), ((V)(((Dp_764 / 2D) - 3.4))), ((V)(2.4)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[48], _ln[48], ((V)(0.6)), ((V)(0.5)), ((V)(3D)), ((V)(8D))))));
}, 1, "", true));
}
}
InvokeC(o_805, "push", ref _mc815[102], Call(box_12, V.Undef, ((V)(0D)), ((V)(by_766)), ((V)(0D)), ((V)((Wd_765 - 6D))), ((V)(16D)), ((V)((Dp_764 - 6D))), fD_808, Lit(ref _sh[49], _ln[49], ((V)(10D)), ((V)(4D)), ((V)("fab")))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((by_766 + 0.6))), ((V)(((Dp_764 / 2D) - 3.2))), ((V)((Wd_765 - 10D))), ((V)(1.6)), ((V)(1.6)), pip_809, (Truthy(brass_771) ? Call(mt_35, V.Undef, Lit(ref _sh[50], _ln[50], ((V)(0.8)))) : Lit(ref _sh[51], _ln[51], ((V)(0.8)), ((V)("fab"))))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((by_766 + 14D))), ((V)(((Dp_764 / 2D) - 3.6))), ((V)((Wd_765 - (AW_763 * 2D)))), ((V)(1.2)), ((V)(1.2)), Call(shade_22, V.Undef, fab_806, ((V)(0.7))), Lit(ref _sh[52], _ln[52], ((V)(0.6)), ((V)("fab")), ((V)(1D)))));
if (Truthy(brass_771)) {
double nn_861 = 0;
nn_861 = System.Math.Floor(((Wd_765 - 20D) / 5D));
Call(rep_36, V.Undef, ((V)(nn_861)), Fn((V _arrowThis869, int _argc862, V i_868, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc870 = _mc;
return PushC(o_805, ref _mc870[103], Call(ball_15, V.Undef, ((V)(((((-Wd_765) / 2D) + 10D) + ((ToNum(Add(i_868, ((V)(0.5)))) * (Wd_765 - 20D)) / nn_861)))), ((V)((by_766 + 4D))), ((V)(((Dp_764 / 2D) - 2.6))), ((V)(0.95)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[53], _ln[53], ((V)(3D)), ((V)(6D)), ((V)(1D))))));
}, 1, "", true));
}
InvokeC(xs_767, "forEach", ref _mc815[108], Fn((V _arrowThis878, int _argc871, V x_877, V _a874, V _a875, V _a876, V[] _rest872) => {
MC[] _mc879 = _mc;
InvokeC(o_805, "push", ref _mc879[104], Call(pillowY_20, V.Undef, x_877, ((V)((by_766 + 15D))), ((V)(cz_772)), ((V)((SW_762 - 3D))), ((V)(15D)), ((V)(cd_773)), fL_807), Call(box_12, V.Undef, x_877, ((V)((by_766 + 16D))), ((V)((cf_774 - 1.4))), ((V)((SW_762 - 7D))), ((V)(10D)), ((V)(2.4)), Call(shade_22, V.Undef, fab_806, ((V)(0.97))), Lit(ref _sh[54], _ln[54], ((V)(2D)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((by_766 + 16.2))), ((V)((by_766 + 26.4)))), "forEach", ref _mc879[106], Fn((V _arrowThis887, int _argc880, V y_886, V _a883, V _a884, V _a885, V[] _rest881) => {
MC[] _mc888 = _mc;
return PushC(o_805, ref _mc888[105], Call(slabX_17, V.Undef, x_877, y_886, ((V)((cf_774 - 0.1))), ((V)((SW_762 - 7D))), ((V)(1.1)), ((V)(1.1)), pip_809, (Truthy(brass_771) ? Call(mt_35, V.Undef, Lit(ref _sh[55], _ln[55], ((V)(0.5)), ((V)(1D)))) : Lit(ref _sh[56], _ln[56], ((V)(0.5)), ((V)("fab")), ((V)(1D))))));
}, 1, "", true));
if (SEqS(st_759, "chester")) {
PushC(o_805, ref _mc879[107], Call(ball_15, V.Undef, x_877, ((V)((by_766 + 30.6))), ((V)((cz_772 + 4D))), ((V)(1.6)), (Truthy(brass_771) ? GOLD_28 : Call(shade_22, V.Undef, fab_806, ((V)(0.6)))), Call(mt_35, V.Undef, Lit(ref _sh[57], _ln[57], ((V)(0.5)), ((V)(3D)), ((V)(8D)), ((V)(1D))))));
}
return default;
}, 1, "", true));
PushC(o_805, ref _mc815[109], Call(slab_16, V.Undef, ((V)(0D)), ((V)((by_766 + 12D))), ((V)(bz_770)), ((V)(((Wd_765 - (AW_763 * 2D)) + 8D))), ((V)(bh_769)), ((V)(16D)), fab_806, Lit(ref _sh[58], _ln[58], ((V)((SEqS(st_759, "chester") ? 6D : 14D))), ((V)(1D)), ((V)("fab")))));
if (SEqS(st_759, "chester")) {
double rows_889 = 0;
double cols_890 = 0;
rows_889 = 3D;
cols_890 = ((ToNum(n_758) * 3D) + 1D);
Call(rep_36, V.Undef, ((V)(rows_889)), Fn((V _arrowThis898, int _argc891, V j_897, V _a894, V _a895, V _a896, V[] _rest892) => {
return Call(rep_36, V.Undef, ((V)((cols_890 - (ToNum(j_897) % 2D)))), Fn((V _arrowThis906, int _argc899, V i_905, V _a902, V _a903, V _a904, V[] _rest900) => {
MC[] _mc909 = _mc;
double x_907 = 0;
double y_908 = 0;
x_907 = ((((-Wd_765) / 2D) + AW_763) + (((Wd_765 - (AW_763 * 2D)) * ToNum(Add(i_905, ((V)((NumTruthy((ToNum(j_897) % 2D)) ? 1D : 0.5)))))) / cols_890));
y_908 = ((by_766 + 20D) + (ToNum(j_897) * 10D));
InvokeC(o_805, "push", ref _mc909[110], Call(ball_15, V.Undef, ((V)(x_907)), ((V)(y_908)), ((V)((bz_770 + 8.1))), ((V)(3.6)), Call(shade_22, V.Undef, fab_806, ((V)(0.8))), Lit(ref _sh[59], _ln[59], ((V)(0.22)), ((V)(3D)), ((V)(10D)), ((V)(1D)), ((V)(0D)))), Call(ball_15, V.Undef, ((V)(x_907)), ((V)(y_908)), ((V)((bz_770 + 8.7))), ((V)(1.8)), (Truthy(brass_771) ? GOLD_28 : Call(shade_22, V.Undef, fab_806, ((V)(0.58)))), Call(mt_35, V.Undef, Lit(ref _sh[60], _ln[60], ((V)(3D)), ((V)(8D)), ((V)(1D))))));
return default;
}, 1, "", true));
}, 1, "", true));
InvokeC(o_805, "push", ref _mc815[111], Call(solid_11, V.Undef, Lit(ref _sh[61], _ln[61], ((V)("x")), ((V)("el")), Arr(((V)((bz_770 + 2D))), ((V)(((by_766 + 12D) + bh_769)))), ((V)(9D)), ((V)(6D)), ((V)(14D)), Arr(Arr(((V)(((((-Wd_765) / 2D) + AW_763) - 2D))), ((V)(2.5)), ((V)(0.85))), Arr(((V)(((((-Wd_765) / 2D) + AW_763) + 1D))), ((V)(0D))), Arr(((V)((((Wd_765 / 2D) - AW_763) - 1D))), ((V)(0D))), Arr(((V)((((Wd_765 / 2D) - AW_763) + 2D))), ((V)(2.5)), ((V)(0.85)))), fab_806, ((V)(1D)))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((((by_766 + 12D) + bh_769) - 5.4))), ((V)((bz_770 + 9.4))), ((V)(((Wd_765 - (AW_763 * 2D)) - 2D))), ((V)(1.4)), ((V)(1.2)), pip_809, (Truthy(brass_771) ? Call(mt_35, V.Undef, Lit(ref _sh[62], _ln[62], ((V)(0.6)))) : Lit(ref _sh[63], _ln[63], ((V)(0.6)), ((V)("fab"))))));
if (Truthy(gold_760)) {
PushC(o_805, ref _mc815[112], Call(ball_15, V.Undef, ((V)(0D)), ((V)((((by_766 + 12D) + bh_769) + 6D))), ((V)((bz_770 + 2D))), ((V)(4D)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[64], _ln[64], ((V)(0.8)), ((V)(0.5)), ((V)(4D)), ((V)(10D))))));
}
} else {
InvokeC(xs_767, "forEach", ref _mc815[115], Fn((V _arrowThis917, int _argc910, V x_916, V _a913, V _a914, V _a915, V[] _rest911) => {
MC[] _mc927 = _mc;
return InvokeC(Arr(((V)((-1D))), ((V)(0D)), ((V)(1D))), "forEach", ref _mc927[114], Fn((V _arrowThis925, int _argc918, V t_924, V _a921, V _a922, V _a923, V[] _rest919) => {
MC[] _mc926 = _mc;
return PushC(o_805, ref _mc926[113], Call(pillowZ_21, V.Undef, Add(x_916, ((V)((ToNum(t_924) * 17D)))), ((V)((by_766 + 26D))), ((V)((bz_770 + 9D))), ((V)(16D)), ((V)((bh_769 - 14D))), ((V)(8D)), (Truthy(t_924) ? fab_806 : fL_807)));
}, 1, "", true));
}, 1, "", true));
}
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc815[125], Fn((V _arrowThis935, int _argc928, V sg_934, V _a931, V _a932, V _a933, V[] _rest929) => {
MC[] _mc940 = _mc;
double x_936 = 0;
double z0_937 = 0;
double z1_938 = 0;
double xr_939 = 0;
x_936 = (ToNum(sg_934) * ((Wd_765 / 2D) - (AW_763 / 2D)));
z0_937 = (((-Dp_764) / 2D) + 3D);
z1_938 = ((Dp_764 / 2D) - 3D);
xr_939 = (x_936 + (ToNum(sg_934) * 2D));
InvokeC(o_805, "push", ref _mc940[116], Call(box_12, V.Undef, ((V)(x_936)), ((V)(by_766)), ((V)(((z0_937 + z1_938) / 2D))), ((V)((AW_763 - 2D))), ((V)(ah_768)), ((V)((z1_938 - z0_937))), fab_806, Lit(ref _sh[65], _ln[65], ((V)(6D)), ((V)(1D)), ((V)("fab")))), Call(solid_11, V.Undef, Lit(ref _sh[66], _ln[66], ((V)("z")), ((V)("el")), Arr(((V)(xr_939)), ((V)((by_766 + ah_768)))), ((V)(((AW_763 / 2D) + 4D))), ((V)(8D)), ((V)(16D)), Arr(Arr(((V)(z0_937)), ((V)(2.5)), ((V)(0.85))), Arr(((V)((z0_937 + 2.5))), ((V)(0D))), Arr(((V)((z1_938 - 2.5))), ((V)(0D))), Arr(((V)(z1_938)), ((V)(2.5)), ((V)(0.85)))), fab_806, ((V)(1D)))));
InvokeC(o_805, "push", ref _mc940[117], Call(box_12, V.Undef, ((V)(x_936)), ((V)((by_766 + 2D))), ((V)((z1_938 + 0.1))), ((V)((AW_763 - 7D))), ((V)((ah_768 - 8D))), ((V)(1D)), Call(shade_22, V.Undef, fab_806, ((V)(0.92))), Lit(ref _sh[67], _ln[67], ((V)(3D)), ((V)(1D)), ((V)("fab")))), Call(disc_19, V.Undef, ((V)(xr_939)), ((V)((by_766 + ah_768))), ((V)((z1_938 + 0.3))), ((V)(((AW_763 / 2D) + 1D))), ((V)(1.2)), Call(shade_22, V.Undef, fab_806, ((V)(0.9))), Lit(ref _sh[68], _ln[68], ((V)("fab")))));
PushC(o_805, ref _mc940[118], Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[69], _ln[69], ((V)("z")), ((V)("arc")), Arr(((V)(xr_939)), ((V)((by_766 + ah_768)))), ((V)(((AW_763 / 2D) + 1.6))), ((V)(8.6)), ((V)(1D)), ((V)(0D)), ((V)((2D * PI_32))), ((V)(18D)), Arr(Arr(((V)((z1_938 + 0.9))), ((V)(0D))), Arr(((V)((z1_938 + 1.7))), ((V)(0D)))), pip_809, ((V)(1D))), (Truthy(brass_771) ? Lit(ref _sh[70], _ln[70], ((V)("metal"))) : Lit(ref _sh[71], _ln[71], ((V)("fab")))))));
PushC(o_805, ref _mc940[119], Call(ball_15, V.Undef, ((V)(xr_939)), ((V)((by_766 + ah_768))), ((V)((z1_938 + 1.6))), ((V)(2.8)), (Truthy(gold_760) ? GOLD_28 : Call(shade_22, V.Undef, fab_806, ((V)(0.75)))), Object_assign(Lit(ref _sh[72], _ln[72], ((V)(0.5))), (Truthy(gold_760) ? Call(mt_35, V.Undef, Lit(ref _sh[73], _ln[73], ((V)(4D)), ((V)(10D)))) : Lit(ref _sh[74], _ln[74], ((V)(4D)), ((V)(10D)), ((V)("fab")))))));
if (Truthy(brass_771)) {
Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis948, int _argc941, V i_947, V _a944, V _a945, V _a946, V[] _rest942) => {
MC[] _mc949 = _mc;
return PushC(o_805, ref _mc949[120], Call(ball_15, V.Undef, ((V)(x_936)), ((V)(((by_766 + 4D) + ((ToNum(i_947) * (ah_768 - 12D)) / 5D)))), ((V)((z1_938 + 0.8))), ((V)(1.1)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[75], _ln[75], ((V)(3D)), ((V)(6D)), ((V)(1D))))));
}, 1, "", true));
}
PushC(o_805, ref _mc940[122], Call(solid_11, V.Undef, Lit(ref _sh[76], _ln[76], ((V)("x")), ((V)("el")), Arr(((V)((-4D))), ((V)((by_766 + 26D)))), ((V)(9D)), ((V)(9D)), ((V)(14D)), InvokeC(Arr(Arr(((V)((ToNum(sg_934) * (((Wd_765 / 2D) - AW_763) - 1D)))), ((V)(0D)), ((V)(0.7))), Arr(((V)((ToNum(sg_934) * (((Wd_765 / 2D) - AW_763) - 24D)))), ((V)(0D)), ((V)(0.7)))), "sort", ref _mc940[121], Fn((V _arrowThis958, int _argc950, V a_956, V b_957, V _a954, V _a955, V[] _rest951) => {
return ((V)((ToNum(GetI(a_956, 0)) - ToNum(GetI(b_957, 0)))));
}, 2, "", true)), Call(shade_22, V.Undef, fab_806, ((V)(1.14))), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((ToNum(sg_934) * (((Wd_765 / 2D) - AW_763) - 1.5)))), ((V)((ToNum(sg_934) * (((Wd_765 / 2D) - AW_763) - 23.5))))), "forEach", ref _mc940[124], Fn((V _arrowThis966, int _argc959, V px_965, V _a962, V _a963, V _a964, V[] _rest960) => {
MC[] _mc967 = _mc;
return PushC(o_805, ref _mc967[123], Call(solid_11, V.Undef, Object_assign(Lit(ref _sh[77], _ln[77], ((V)("x")), ((V)("el")), Arr(((V)((-4D))), ((V)((by_766 + 26D)))), ((V)(6D)), ((V)(6D)), ((V)(14D)), Arr(Arr(((V)((ToNum(px_965) - 0.5))), ((V)(0D))), Arr(Add(px_965, ((V)(0.5))), ((V)(0D)))), pip_809, ((V)(1D))), (Truthy(brass_771) ? Lit(ref _sh[78], _ln[78], ((V)("metal"))) : Lit(ref _sh[79], _ln[79], ((V)("fab")))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc815[129], Fn((V _arrowThis975, int _argc968, V sg_974, V _a971, V _a972, V _a973, V[] _rest969) => {
MC[] _mc979 = _mc;
double px_976 = 0;
double pz_977 = 0;
V pc_978 = default;
px_976 = (ToNum(sg_974) * (((Wd_765 / 2D) - AW_763) - 22D));
pz_977 = (bz_770 + 19D);
pc_978 = (LtN(sg_974, 0D) ? pil_812 : Call(shade_22, V.Undef, pil_812, ((V)(0.88))));
InvokeC(o_805, "push", ref _mc979[126], Call(pillowZ_21, V.Undef, ((V)(px_976)), ((V)((by_766 + 27D))), ((V)(pz_977)), ((V)(30D)), ((V)(28D)), ((V)(10D)), pc_978), Call(slabX_17, V.Undef, ((V)(px_976)), ((V)(((by_766 + 27D) + 27D))), ((V)((pz_977 + 2D))), ((V)(28D)), ((V)(1D)), ((V)(1D)), Call(shade_22, V.Undef, pc_978, ((V)(0.7))), Lit(ref _sh[80], _ln[80], ((V)(0.5)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-14D))), ((V)(14D))), "forEach", ref _mc979[128], Fn((V _arrowThis987, int _argc980, V t_986, V _a983, V _a984, V _a985, V[] _rest981) => {
MC[] _mc988 = _mc;
return PushC(o_805, ref _mc988[127], Call(ball_15, V.Undef, Add(((V)(px_976)), t_986), ((V)(((by_766 + 27D) + 28D))), ((V)((pz_977 + 3D))), ((V)(1.6)), (Truthy(brass_771) ? GOLD_28 : Call(shade_22, V.Undef, pc_978, ((V)(0.7)))), Lit(ref _sh[81], _ln[81], ((V)(1.6)), ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
return default;
}, 1, "", true));
if (GeN(n_758, 3D)) {
InvokeC(o_805, "push", ref _mc815[130], Call(pillowZ_21, V.Undef, ((V)(0D)), ((V)((by_766 + 28D))), ((V)((bz_770 + 20D))), ((V)(36D)), ((V)(16D)), ((V)(9D)), (Truthy(GetC(S_756, "pil", ref _ic814[78])) ? Call(shade_22, V.Undef, GetC(S_756, "pil", ref _ic814[77]), ((V)(1.1))) : Call(shade_22, V.Undef, fab_806, ((V)(1.18))))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((by_766 + 36D))), ((V)((bz_770 + 25D))), ((V)(30D)), ((V)(4D)), ((V)(0.6)), pip_809, (Truthy(brass_771) ? Call(mt_35, V.Undef, Lit(ref _sh[82], _ln[82], ((V)(0.4)), ((V)(1D)))) : Lit(ref _sh[83], _ln[83], ((V)(0.4)), ((V)("fab")), ((V)(1D))))));
}
{
double x_989 = 0;
double tz_990 = 0;
x_989 = ((-((Wd_765 / 2D) - (AW_763 / 2D))) - 2D);
tz_990 = 2D;
InvokeC(o_805, "push", ref _mc815[131], Call(box_12, V.Undef, ((V)(x_989)), ((V)(((by_766 + ah_768) + 5.6))), ((V)(tz_990)), ((V)((AW_763 + 6D))), ((V)(3.2)), ((V)(30D)), thr_813, Lit(ref _sh[84], _ln[84], ((V)(1.6)), ((V)(1.4)), ((V)(1D)), ((V)("fab")))), Call(box_12, V.Undef, ((V)((((-Wd_765) / 2D) - 2.6))), ((V)(((by_766 + ah_768) - 16D))), ((V)(tz_990)), ((V)(2.6)), ((V)(24D)), ((V)(30D)), thr_813, Lit(ref _sh[85], _ln[85], ((V)(1.2)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-9D))), ((V)(9D))), "forEach", ref _mc815[133], Fn((V _arrowThis998, int _argc991, V dz_997, V _a994, V _a995, V _a996, V[] _rest992) => {
MC[] _mc999 = _mc;
return InvokeC(o_805, "push", ref _mc999[132], Call(box_12, V.Undef, ((V)(x_989)), ((V)(((by_766 + ah_768) + 8.9))), Add(((V)(tz_990)), dz_997), ((V)((AW_763 + 6.4))), ((V)(0.3)), ((V)(3D)), pil_812, Lit(ref _sh[86], _ln[86], ((V)(0D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)((((-Wd_765) / 2D) - 4D))), ((V)(((by_766 + ah_768) - 16D))), Add(((V)(tz_990)), dz_997), ((V)(0.3)), ((V)(24.4)), ((V)(3D)), pil_812, Lit(ref _sh[87], _ln[87], ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
Call(rep_36, V.Undef, ((V)(8D)), Fn((V _arrowThis1007, int _argc1000, V i_1006, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
MC[] _mc1008 = _mc;
return PushC(o_805, ref _mc1008[134], Call(box_12, V.Undef, ((V)((((-Wd_765) / 2D) - 2.6))), ((V)(((by_766 + ah_768) - 20D))), ((V)(((tz_990 - 13D) + (ToNum(i_1006) * 3.7)))), ((V)(1D)), ((V)(4D)), ((V)(1D)), Call(shade_22, V.Undef, thr_813, ((V)(0.9))), Lit(ref _sh[88], _ln[88], ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
}
return o_805;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic245[79]);
SetC(N_24, "luxDChair", Fn((V _arrowThis1016, int _argc1009, V S_1015, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
IC[] _ic1020 = _ic;
V gold_1017 = default;
V legc_1018 = default;
V st_1019 = default;
gold_1017 = (!(!(Truthy(GetC(S_1015, "gold", ref _ic1020[80])))) ? V.True : V.False);
legc_1018 = (Truthy(gold_1017) ? GOLD_28 : (GetC(S_1015, "wood", ref _ic1020[81]) is var _t1021 && Truthy(_t1021) ? _t1021 : ((V)("#4a2c1a"))));
st_1019 = (GetC(S_1015, "st", ref _ic1020[82]) is var _t1022 && Truthy(_t1022) ? _t1022 : ((V)("tuft")));
return Lit(ref _sh[103], _ln[103], ((V)(52D)), ((V)(54D)), ((V)("sit")), Arr(Lit(ref _sh[90], _ln[90], ((V)(0D)), ((V)(4D)), ((V)(46D)))), Fn((V _arrowThis1030, int _argc1023, V P_1029, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
MC[] _mc1049 = _mc;
IC[] _ic1035 = _ic;
V o_1031 = default;
V fab_1032 = default;
V lm_1033 = default;
double bh_1034 = 0;
o_1031 = Arr();
fab_1032 = GetC(P_1029, "a", ref _ic1035[83]);
lm_1033 = (Truthy(gold_1017) ? Call(mt_35, V.Undef, Lit(ref _sh[91], _ln[91], ((V)(8D)))) : Lit(ref _sh[92], _ln[92], ((V)(8D)), ((V)("wood"))));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-17D)))), Arr(((V)(17D)), ((V)((-17D)))), Arr(((V)((-17D))), ((V)(17D))), Arr(((V)(17D)), ((V)(17D)))), "forEach", ref _mc1049[136], Fn((V _arrowThis1047, int _argc1036, V _a1038, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
MC[] _mc1048 = _mc;
V x_1044 = default;
V z_1046 = default;
{ V _t1042 = ListOf(_a1038);
{ V _t1043 = GetIdx(_t1042, 0D);
x_1044 = _t1043; }
{ V _t1045 = GetIdx(_t1042, 1D);
z_1046 = _t1045; }
}
return PushC(o_1031, ref _mc1048[135], Call(cyl_14, V.Undef, x_1044, ((V)(0D)), z_1046, ((V)(2.4)), ((V)(34D)), legc_1018, Object_assign(NewObj(0).V, lm_1033, Lit(ref _sh[93], _ln[93], Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(26D)), ((V)(0D)), ((V)(1D))), Arr(((V)(34D)), ((V)(0D)), ((V)(1.1))))))));
}, 1, "", true));
if (Truthy(gold_1017)) {
InvokeC(Arr(((V)((-17D))), ((V)(17D))), "forEach", ref _mc1049[138], Fn((V _arrowThis1057, int _argc1050, V x_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
MC[] _mc1058 = _mc;
return PushC(o_1031, ref _mc1058[137], Call(ball_15, V.Undef, x_1056, ((V)(0.6)), ((V)(17D)), ((V)(2.6)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[94], _ln[94], ((V)(3D)), ((V)(8D))))));
}, 1, "", true));
}
InvokeC(o_1031, "push", ref _mc1049[139], Call(box_12, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(1D)), ((V)(42D)), ((V)(4D)), ((V)(42D)), legc_1018, (Truthy(gold_1017) ? Call(mt_35, V.Undef, Lit(ref _sh[95], _ln[95], ((V)(3D)))) : Lit(ref _sh[96], _ln[96], ((V)(3D)), ((V)("wood"))))), Call(cush_13, V.Undef, ((V)(0D)), ((V)(35D)), ((V)(2D)), ((V)(40D)), ((V)(9D)), ((V)(40D)), fab_1032, Lit(ref _sh[97], _ln[97], ((V)(12D)))));
bh_1034 = 52D;
InvokeC(o_1031, "push", ref _mc1049[140], Call(box_12, V.Undef, ((V)(0D)), ((V)(38D)), ((V)((-19D))), ((V)(40D)), ((V)(bh_1034)), ((V)(7D)), legc_1018, (Truthy(gold_1017) ? Call(mt_35, V.Undef, Lit(ref _sh[98], _ln[98], ((V)(12D)))) : Lit(ref _sh[99], _ln[99], ((V)(12D)), ((V)("wood"))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(41D)), ((V)((-15.4))), ((V)(34D)), ((V)((bh_1034 - 6D))), ((V)(4D)), fab_1032, Lit(ref _sh[100], _ln[100], ((V)(10D)), ((V)(1D)), ((V)("fab")))));
if (SEqS(st_1019, "tuft")) {
Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis1066, int _argc1059, V j_1065, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
return Call(rep_36, V.Undef, ((V)((3D - (ToNum(j_1065) % 2D)))), Fn((V _arrowThis1074, int _argc1067, V i_1073, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
MC[] _mc1075 = _mc;
return PushC(o_1031, ref _mc1075[141], Call(ball_15, V.Undef, ((V)((((-11D) + (ToNum(i_1073) * 11D)) + ((ToNum(j_1065) % 2D) * 5.5)))), ((V)((52D + (ToNum(j_1065) * 11D)))), ((V)((-13D))), ((V)(1.5)), (Truthy(gold_1017) ? GOLD_28 : Call(shade_22, V.Undef, fab_1032, ((V)(0.6)))), Call(mt_35, V.Undef, Lit(ref _sh[101], _ln[101], ((V)(3D)), ((V)(8D)), ((V)(1D))))));
}, 1, "", true));
}, 1, "", true));
} else {
InvokeC(Arr(((V)((-10D))), ((V)(0D)), ((V)(10D))), "forEach", ref _mc1049[143], Fn((V _arrowThis1083, int _argc1076, V x_1082, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
MC[] _mc1084 = _mc;
return PushC(o_1031, ref _mc1084[142], Call(pillowZ_21, V.Undef, x_1082, ((V)(44D)), ((V)((-13.2))), ((V)(9.4)), ((V)((bh_1034 - 12D))), ((V)(3D)), Call(shade_22, V.Undef, fab_1032, ((V)(1.06)))));
}, 1, "", true));
}
if (Truthy(gold_1017)) {
PushC(o_1031, ref _mc1049[144], Call(ball_15, V.Undef, ((V)(0D)), ((V)(((38D + bh_1034) + 1D))), ((V)((-19D))), ((V)(3.2)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[102], _ln[102], ((V)(4D)), ((V)(10D))))));
}
return o_1031;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic245[84]);
SetC(N_24, "futon", Fn((V _arrowThis1092, int _argc1085, V S_1091, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
double W_1093 = 0;
double Dp_1094 = 0;
double by_1095 = 0;
V pine_1096 = default;
V pD_1097 = default;
W_1093 = 150D;
Dp_1094 = 72D;
by_1095 = 13D;
pine_1096 = ((V)("#c9a26b"));
pD_1097 = Call(shade_22, V.Undef, pine_1096, ((V)(0.8)));
return Lit(ref _sh[119], _ln[119], ((V)((W_1093 + 12D))), ((V)((Dp_1094 + 6D))), ((V)("sit")), Arr(Lit(ref _sh[104], _ln[104], ((V)((-32D))), ((V)(8D)), ((V)((by_1095 + 22D)))), Lit(ref _sh[105], _ln[105], ((V)(32D)), ((V)(8D)), ((V)((by_1095 + 22D))))), Fn((V _arrowThis1105, int _argc1098, V P_1104, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
MC[] _mc1139 = _mc;
V o_1106 = default;
V fab_1107 = default;
V fL_1108 = default;
V fD_1109 = default;
V tie_1110 = default;
o_1106 = Arr();
fab_1107 = ((V)("#5d6b8a"));
fL_1108 = Call(shade_22, V.Undef, fab_1107, ((V)(1.08)));
fD_1109 = Call(shade_22, V.Undef, fab_1107, ((V)(0.78)));
tie_1110 = Call(shade_22, V.Undef, fab_1107, ((V)(0.62)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1139[149], Fn((V _arrowThis1118, int _argc1111, V sg_1117, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
MC[] _mc1129 = _mc;
double x_1119 = 0;
x_1119 = (ToNum(sg_1117) * ((W_1093 / 2D) + 2D));
InvokeC(Arr(((V)((((-Dp_1094) / 2D) + 4D))), ((V)(((Dp_1094 / 2D) - 4D)))), "forEach", ref _mc1129[146], Fn((V _arrowThis1127, int _argc1120, V z_1126, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
MC[] _mc1128 = _mc;
return PushC(o_1106, ref _mc1128[145], Call(box_12, V.Undef, ((V)(x_1119)), ((V)(0D)), z_1126, ((V)(6D)), ((V)(40D)), ((V)(6D)), pD_1097, Lit(ref _sh[106], _ln[106], ((V)(1.5)), ((V)("wood")))));
}, 1, "", true));
InvokeC(o_1106, "push", ref _mc1129[147], Call(box_12, V.Undef, ((V)(x_1119)), ((V)(26D)), ((V)(0D)), ((V)(7D)), ((V)(5D)), ((V)(Dp_1094)), pine_1096, Lit(ref _sh[107], _ln[107], ((V)(1.5)), ((V)("wood")))), Call(box_12, V.Undef, ((V)(x_1119)), ((V)(8D)), ((V)(0D)), ((V)(5D)), ((V)(4D)), ((V)((Dp_1094 - 8D))), pD_1097, Lit(ref _sh[108], _ln[108], ((V)(1D)), ((V)("wood")))));
Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis1137, int _argc1130, V i_1136, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
MC[] _mc1138 = _mc;
return PushC(o_1106, ref _mc1138[148], Call(box_12, V.Undef, ((V)(x_1119)), ((V)(12D)), ((V)(((((-Dp_1094) / 2D) + 18D) + (ToNum(i_1136) * 18D)))), ((V)(4D)), ((V)(14D)), ((V)(3D)), pine_1096, Lit(ref _sh[109], _ln[109], ((V)(1D)), ((V)("wood")))));
}, 1, "", true));
return default;
}, 1, "", true));
PushC(o_1106, ref _mc1139[150], Call(box_12, V.Undef, ((V)(0D)), ((V)((by_1095 - 4D))), ((V)(0D)), ((V)(W_1093)), ((V)(4D)), ((V)((Dp_1094 - 6D))), pD_1097, Lit(ref _sh[110], _ln[110], ((V)(1D)), ((V)("wood")))));
Call(rep_36, V.Undef, ((V)(7D)), Fn((V _arrowThis1147, int _argc1140, V i_1146, V _a1143, V _a1144, V _a1145, V[] _rest1141) => {
MC[] _mc1148 = _mc;
return PushC(o_1106, ref _mc1148[151], Call(box_12, V.Undef, ((V)(((((-W_1093) / 2D) + 10D) + ((ToNum(i_1146) * (W_1093 - 20D)) / 6D)))), ((V)((by_1095 + 8D))), ((V)((((-Dp_1094) / 2D) + 1D))), ((V)(4D)), ((V)(44D)), ((V)(3D)), pine_1096, Lit(ref _sh[111], _ln[111], ((V)(1D)), ((V)("wood")))));
}, 1, "", true));
PushC(o_1106, ref _mc1139[152], Call(slabX_17, V.Undef, ((V)(0D)), ((V)((by_1095 + 50D))), ((V)((((-Dp_1094) / 2D) + 1D))), ((V)((W_1093 + 4D))), ((V)(5D)), ((V)(4D)), pine_1096, Lit(ref _sh[112], _ln[112], ((V)(1.5)), ((V)("wood")))));
PushC(o_1106, ref _mc1139[153], Call(box_12, V.Undef, ((V)(0D)), ((V)(by_1095)), ((V)(3D)), ((V)((W_1093 - 2D))), ((V)(10D)), ((V)((Dp_1094 - 16D))), fD_1109, Lit(ref _sh[113], _ln[113], ((V)(6D)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1139[155], Fn((V _arrowThis1156, int _argc1149, V sg_1155, V _a1152, V _a1153, V _a1154, V[] _rest1150) => {
MC[] _mc1157 = _mc;
return PushC(o_1106, ref _mc1157[154], Call(pillowY_20, V.Undef, ((V)((ToNum(sg_1155) * 38D))), ((V)((by_1095 + 9D))), ((V)(5D)), ((V)(64D)), ((V)(8D)), ((V)((Dp_1094 - 20D))), fL_1108, Lit(ref _sh[114], _ln[114], ((V)("fab")))));
}, 1, "", true));
PushC(o_1106, ref _mc1139[156], Call(solid_11, V.Undef, Lit(ref _sh[115], _ln[115], ((V)("x")), ((V)("el")), Arr(((V)((((-Dp_1094) / 2D) + 12D))), ((V)((by_1095 + 13D)))), ((V)(9D)), ((V)(8D)), ((V)(14D)), Arr(Arr(((V)((((-W_1093) / 2D) + 1D))), ((V)(2D)), ((V)(0.85))), Arr(((V)((((-W_1093) / 2D) + 3D))), ((V)(0D))), Arr(((V)(((W_1093 / 2D) - 3D))), ((V)(0D))), Arr(((V)(((W_1093 / 2D) - 1D))), ((V)(2D)), ((V)(0.85)))), fab_1107, ((V)(1D)), ((V)("fab")))));
PushC(o_1106, ref _mc1139[157], Call(slab_16, V.Undef, ((V)(0D)), ((V)((by_1095 + 14D))), ((V)((((-Dp_1094) / 2D) + 10D))), ((V)((W_1093 - 2D))), ((V)(34D)), ((V)(12D)), fab_1107, Lit(ref _sh[116], _ln[116], ((V)(9D)), ((V)(1D)), ((V)("fab")))));
InvokeC(Arr(((V)((-48D))), ((V)((-16D))), ((V)(16D)), ((V)(48D))), "forEach", ref _mc1139[159], Fn((V _arrowThis1165, int _argc1158, V x_1164, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
MC[] _mc1166 = _mc;
InvokeC(o_1106, "push", ref _mc1166[158], Call(ball_15, V.Undef, x_1164, ((V)((by_1095 + 16.6))), ((V)(4D)), ((V)(1.6)), tie_1110, Lit(ref _sh[117], _ln[117], ((V)(3D)), ((V)(8D)), ((V)(1D)))), Call(ball_15, V.Undef, x_1164, ((V)((by_1095 + 34D))), ((V)((((-Dp_1094) / 2D) + 16.4))), ((V)(1.6)), tie_1110, Lit(ref _sh[118], _ln[118], ((V)(3D)), ((V)(8D)), ((V)(1D)))));
return default;
}, 1, "", true));
return o_1106;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic245[85]);
SetC(N_24, "rchair", Fn((V _arrowThis1174, int _argc1167, V S_1173, V _a1170, V _a1171, V _a1172, V[] _rest1168) => {
MC[] _mc1181 = _mc;
IC[] _ic1180 = _ic;
V k_1175 = default;
V nm_1176 = default;
V met_1177 = default;
V st_1178 = default;
V LG_1179 = default;
k_1175 = GetC(S_1173, "k", ref _ic1180[86]);
nm_1176 = GetC(S_1173, "nm", ref _ic1180[87]);
met_1177 = Call(metal_34, V.Undef, k_1175);
st_1178 = (GetC(S_1173, "st2", ref _ic1180[88]) is var _t1182 && Truthy(_t1182) ? _t1182 : ((V)((Truthy(InvokeC(NewRegExp(RX20, "folding", ""), "test", ref _mc1181[164], nm_1176)) ? "fold" : (Truthy(InvokeC(NewRegExp(RX19, "windsor|spindle", ""), "test", ref _mc1181[163], nm_1176)) ? "windsor" : (Truthy(InvokeC(NewRegExp(RX18, "thonet|bentwood|cane", ""), "test", ref _mc1181[162], nm_1176)) ? "thonet" : (Truthy(InvokeC(NewRegExp(RX17, "papasan", ""), "test", ref _mc1181[161], nm_1176)) ? "papasan" : (Truthy(InvokeC(NewRegExp(RX16, "boucl\u00e9|boucle|upholstered|dining armchair", ""), "test", ref _mc1181[160], nm_1176)) ? "tub" : "mod"))))))));
LG_1179 = Arr(Arr(((V)((-17D))), ((V)((-17D)))), Arr(((V)(17D)), ((V)((-17D)))), Arr(((V)((-17D))), ((V)(17D))), Arr(((V)(17D)), ((V)(17D))));
if (SEqS(st_1178, "fold")) {
return Lit(ref _sh[128], _ln[128], ((V)(48D)), ((V)(48D)), ((V)("sit")), Arr(Lit(ref _sh[120], _ln[120], ((V)(0D)), ((V)(4D)), ((V)(46D)))), Fn((V _arrowThis1190, int _argc1183, V P_1189, V _a1186, V _a1187, V _a1188, V[] _rest1184) => {
MC[] _mc1207 = _mc;
IC[] _ic1208 = _ic;
V o_1191 = default;
V ir_1192 = default;
V wd_1193 = default;
o_1191 = Arr();
ir_1192 = (SEqS(k_1175, "junk") ? ((V)("#6b6e73")) : IRON_33);
wd_1193 = ((V)("#c49a62"));
InvokeC(LG_1179, "forEach", ref _mc1207[166], Fn((V _arrowThis1205, int _argc1194, V _a1196, V _a1197, V _a1198, V _a1199, V[] _rest1195) => {
MC[] _mc1206 = _mc;
V x_1202 = default;
V z_1204 = default;
{ V _t1200 = ListOf(_a1196);
{ V _t1201 = GetIdx(_t1200, 0D);
x_1202 = _t1201; }
{ V _t1203 = GetIdx(_t1200, 1D);
z_1204 = _t1203; }
}
return PushC(o_1191, ref _mc1206[165], Call(cyl_14, V.Undef, x_1202, ((V)(0D)), z_1204, ((V)(1.7)), ((V)(38D)), ir_1192, Call(mt_35, V.Undef, Lit(ref _sh[121], _ln[121], ((V)(6D))))));
}, 1, "", true));
Invoke(o_1191, "push", Call(slabX_17, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(17D)), ((V)(36D)), ((V)(1.6)), ((V)(1.6)), ir_1192, Call(mt_35, V.Undef, Lit(ref _sh[122], _ln[122], ((V)(0.8))))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)(12D)), ((V)((-17D))), ((V)(36D)), ((V)(1.6)), ((V)(1.6)), ir_1192, Call(mt_35, V.Undef, Lit(ref _sh[123], _ln[123], ((V)(0.8))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(2D)), ((V)(42D)), ((V)(3.4)), ((V)(40D)), wd_1193, Lit(ref _sh[124], _ln[124], ((V)(2D)), ((V)("wood")))), Call(cyl_14, V.Undef, ((V)((-17D))), ((V)(38D)), ((V)((-18D))), ((V)(1.7)), ((V)(40D)), ir_1192, Call(mt_35, V.Undef, Lit(ref _sh[125], _ln[125], ((V)(6D))))), Call(cyl_14, V.Undef, ((V)(17D)), ((V)(38D)), ((V)((-18D))), ((V)(1.7)), ((V)(40D)), ir_1192, Call(mt_35, V.Undef, Lit(ref _sh[126], _ln[126], ((V)(6D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(60D)), ((V)((-18.5))), ((V)(40D)), ((V)(14D)), ((V)(3D)), wd_1193, Lit(ref _sh[127], _ln[127], ((V)(2D)), ((V)("wood")))), Call(pillowY_20, V.Undef, ((V)(0D)), ((V)(39.4)), ((V)(4D)), ((V)(34D)), ((V)(7D)), ((V)(30D)), GetC(P_1189, "a", ref _ic1208[89])));
return o_1191;
return default;
}, 1, "build", true));
}
if (SEqS(st_1178, "windsor")) {
return Lit(ref _sh[137], _ln[137], ((V)(50D)), ((V)(50D)), ((V)("sit")), Arr(Lit(ref _sh[129], _ln[129], ((V)(0D)), ((V)(3D)), ((V)(44D)))), Fn((V _arrowThis1216, int _argc1209, V P_1215, V _a1212, V _a1213, V _a1214, V[] _rest1210) => {
MC[] _mc1234 = _mc;
IC[] _ic1220 = _ic;
V o_1217 = default;
V pc_1218 = default;
double sh_1219 = 0;
o_1217 = Arr();
pc_1218 = GetC(P_1215, "a", ref _ic1220[90]);
sh_1219 = 38D;
InvokeC(LG_1179, "forEach", ref _mc1234[168], Fn((V _arrowThis1232, int _argc1221, V _a1223, V _a1224, V _a1225, V _a1226, V[] _rest1222) => {
MC[] _mc1233 = _mc;
V x_1229 = default;
V z_1231 = default;
{ V _t1227 = ListOf(_a1223);
{ V _t1228 = GetIdx(_t1227, 0D);
x_1229 = _t1228; }
{ V _t1230 = GetIdx(_t1227, 1D);
z_1231 = _t1230; }
}
return PushC(o_1217, ref _mc1233[167], Call(cyl_14, V.Undef, ((V)((ToNum(x_1229) * 0.95))), ((V)(0D)), ((V)((ToNum(z_1231) * 0.95))), ((V)(2.2)), ((V)(sh_1219)), pc_1218, Lit(ref _sh[130], _ln[130], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.7))), Arr(((V)((sh_1219 * 0.5))), ((V)(0D)), ((V)(1.15))), Arr(((V)(sh_1219)), ((V)(0D)), ((V)(0.9)))), ((V)("paint")))));
}, 1, "", true));
InvokeC(o_1217, "push", ref _mc1234[169], Call(slabX_17, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(34D)), ((V)(2D)), ((V)(2D)), pc_1218, Lit(ref _sh[131], _ln[131], ((V)(1D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(sh_1219)), ((V)(2D)), ((V)(23D)), ((V)(5D)), pc_1218, Lit(ref _sh[132], _ln[132], ((V)(21D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(3D)), ((V)(0D)), ((V)(1.02))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.97)))), ((V)("paint")))), Call(cyl_14, V.Undef, ((V)((-19D))), ((V)((sh_1219 + 4D))), ((V)((-17D))), ((V)(1.6)), ((V)(12D)), pc_1218, Lit(ref _sh[133], _ln[133], ((V)(6D)))), Call(cyl_14, V.Undef, ((V)(19D)), ((V)((sh_1219 + 4D))), ((V)((-17D))), ((V)(1.6)), ((V)(12D)), pc_1218, Lit(ref _sh[134], _ln[134], ((V)(6D)))));
PushC(o_1217, ref _mc1234[170], Call(solid_11, V.Undef, Lit(ref _sh[135], _ln[135], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)((sh_1219 + 15D)))), ((V)(20D)), ((V)(30D)), ((V)(3.2)), ((V)(0D)), ((V)(PI_32)), ((V)(12D)), Arr(Arr(((V)((-18.5))), ((V)(0D))), Arr(((V)((-15.5))), ((V)(0D)))), pc_1218, ((V)("paint")))));
InvokeC(Arr(((V)((-13D))), ((V)((-6.5))), ((V)(0D)), ((V)(6.5)), ((V)(13D))), "forEach", ref _mc1234[172], Fn((V _arrowThis1242, int _argc1235, V x_1241, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
MC[] _mc1244 = _mc;
double top_1243 = 0;
top_1243 = (((sh_1219 + 15D) + (30D * System.Math.Sqrt(Max(0D, (1D - Pow((ToNum(x_1241) / 18.4), 2D)))))) - 2D);
PushC(o_1217, ref _mc1244[171], Call(cyl_14, V.Undef, x_1241, ((V)((sh_1219 + 4D))), ((V)((-17D))), ((V)(1.1)), ((V)(((top_1243 - sh_1219) - 4D))), Call(shade_22, V.Undef, pc_1218, ((V)(0.92))), Lit(ref _sh[136], _ln[136], ((V)(6D)), ((V)("paint")))));
return default;
}, 1, "", true));
return o_1217;
return default;
}, 1, "build", true));
}
if (SEqS(st_1178, "thonet")) {
return Lit(ref _sh[148], _ln[148], ((V)(50D)), ((V)(50D)), ((V)("sit")), Arr(Lit(ref _sh[138], _ln[138], ((V)(0D)), ((V)(2D)), ((V)(44D)))), Fn((V _arrowThis1252, int _argc1245, V P_1251, V _a1248, V _a1249, V _a1250, V[] _rest1246) => {
MC[] _mc1269 = _mc;
V o_1253 = default;
V wd_1254 = default;
double sh_1255 = 0;
o_1253 = Arr();
wd_1254 = ((V)("#5e3a22"));
sh_1255 = 38D;
InvokeC(LG_1179, "forEach", ref _mc1269[174], Fn((V _arrowThis1267, int _argc1256, V _a1258, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
MC[] _mc1268 = _mc;
V x_1264 = default;
V z_1266 = default;
{ V _t1262 = ListOf(_a1258);
{ V _t1263 = GetIdx(_t1262, 0D);
x_1264 = _t1263; }
{ V _t1265 = GetIdx(_t1262, 1D);
z_1266 = _t1265; }
}
return PushC(o_1253, ref _mc1268[173], Call(cyl_14, V.Undef, ((V)((ToNum(x_1264) * 0.9))), ((V)(0D)), ((V)((ToNum(z_1266) * 0.9))), ((V)(1.9)), ((V)(sh_1255)), wd_1254, Lit(ref _sh[139], _ln[139], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.75))), Arr(((V)(sh_1255)), ((V)(0D)), ((V)(1.05)))), ((V)("wood")))));
}, 1, "", true));
InvokeC(o_1253, "push", ref _mc1269[175], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(13D)), ((V)(0D)), ((V)(17D)), ((V)(17D)), ((V)(1.8)), ((V)(1.8)), ((V)(0D)), ((V)((2D * PI_32))), wd_1254, Lit(ref _sh[140], _ln[140], ((V)(18D)), ((V)("wood")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(sh_1255)), ((V)(1D)), ((V)(21D)), ((V)(4D)), wd_1254, Lit(ref _sh[141], _ln[141], ((V)(18D)), ((V)("wood")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((sh_1255 + 4D))), ((V)(1D)), ((V)(17.5)), ((V)(0.8)), ((V)("#d8b278")), Lit(ref _sh[142], _ln[142], ((V)(18D)), ((V)("fab")))));
Invoke(o_1253, "push", Call(cyl_14, V.Undef, ((V)((-15D))), ((V)((sh_1255 + 2D))), ((V)((-15D))), ((V)(1.8)), ((V)(26D)), wd_1254, Lit(ref _sh[143], _ln[143], ((V)(6D)), ((V)("wood")))), Call(cyl_14, V.Undef, ((V)(15D)), ((V)((sh_1255 + 2D))), ((V)((-15D))), ((V)(1.8)), ((V)(26D)), wd_1254, Lit(ref _sh[144], _ln[144], ((V)(6D)), ((V)("wood")))), Call(solid_11, V.Undef, Lit(ref _sh[145], _ln[145], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)((sh_1255 + 28D)))), ((V)(15D)), ((V)(16D)), ((V)(2.6)), ((V)(0D)), ((V)(PI_32)), ((V)(12D)), Arr(Arr(((V)((-16.3))), ((V)(0D))), Arr(((V)((-13.7))), ((V)(0D)))), wd_1254, ((V)("wood")))), Call(solid_11, V.Undef, Lit(ref _sh[146], _ln[146], ((V)("z")), ((V)("arc")), Arr(((V)(0D)), ((V)((sh_1255 + 20D)))), ((V)(9D)), ((V)(12D)), ((V)(2D)), ((V)(0D)), ((V)(PI_32)), ((V)(10D)), Arr(Arr(((V)((-16D))), ((V)(0D))), Arr(((V)((-14D))), ((V)(0D)))), wd_1254, ((V)("wood")))), Call(slab_16, V.Undef, ((V)(0D)), ((V)((sh_1255 + 6D))), ((V)((-15D))), ((V)(30D)), ((V)(10D)), ((V)(2D)), ((V)("#d8b278")), Lit(ref _sh[147], _ln[147], ((V)(4D)), ((V)("fab")))));
return o_1253;
return default;
}, 1, "build", true));
}
if (SEqS(st_1178, "tub")) {
return Lit(ref _sh[154], _ln[154], ((V)(56D)), ((V)(54D)), ((V)("sit")), Arr(Lit(ref _sh[149], _ln[149], ((V)(0D)), ((V)(4D)), ((V)(44D)))), Fn((V _arrowThis1277, int _argc1270, V P_1276, V _a1273, V _a1274, V _a1275, V[] _rest1271) => {
MC[] _mc1283 = _mc;
IC[] _ic1282 = _ic;
V o_1278 = default;
V c_1279 = default;
V br_1280 = default;
double sh_1281 = 0;
o_1278 = Arr();
c_1279 = GetC(P_1276, "a", ref _ic1282[91]);
br_1280 = (Truthy(((SEqS(k_1175, "royal") ? V.True : V.False) is var _t1284 && Truthy(_t1284) ? _t1284 : InvokeC(NewRegExp(RX21, "brass|gold", ""), "test", ref _mc1283[176], nm_1176))) ? GOLD_28 : met_1177);
sh_1281 = 30D;
InvokeC(LG_1179, "forEach", ref _mc1283[178], Fn((V _arrowThis1296, int _argc1285, V _a1287, V _a1288, V _a1289, V _a1290, V[] _rest1286) => {
MC[] _mc1297 = _mc;
V x_1293 = default;
V z_1295 = default;
{ V _t1291 = ListOf(_a1287);
{ V _t1292 = GetIdx(_t1291, 0D);
x_1293 = _t1292; }
{ V _t1294 = GetIdx(_t1291, 1D);
z_1295 = _t1294; }
}
return PushC(o_1278, ref _mc1297[177], Call(cyl_14, V.Undef, ((V)((ToNum(x_1293) * 1.05))), ((V)(0D)), ((V)((ToNum(z_1295) * 1.05))), ((V)(1.9)), ((V)(sh_1281)), br_1280, Call(mt_35, V.Undef, Lit(ref _sh[150], _ln[150], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(sh_1281)), ((V)(0D)), ((V)(1.1))))))));
}, 1, "", true));
InvokeC(o_1278, "push", ref _mc1283[179], Call(cush_13, V.Undef, ((V)(0D)), ((V)(sh_1281)), ((V)(2D)), ((V)(50D)), ((V)(12D)), ((V)(48D)), c_1279, Lit(ref _sh[151], _ln[151], ((V)(18D)))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)((sh_1281 + 2D))), ((V)(2D)), ((V)(26D)), ((V)(25D)), ((V)(8D)), ((V)(30D)), ((V)((PI_32 * 0.92))), ((V)((PI_32 * 2.08))), c_1279, Lit(ref _sh[152], _ln[152], ((V)(14D)), ((V)(1D)), ((V)("fab")))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)((sh_1281 + 31.4))), ((V)(2D)), ((V)(26D)), ((V)(25D)), ((V)(8D)), ((V)(1.4)), ((V)((PI_32 * 0.92))), ((V)((PI_32 * 2.08))), br_1280, Call(mt_35, V.Undef, Lit(ref _sh[153], _ln[153], ((V)(14D))))), Call(pillowY_20, V.Undef, ((V)(0D)), ((V)((sh_1281 + 9D))), ((V)(6D)), ((V)(38D)), ((V)(6D)), ((V)(30D)), Call(shade_22, V.Undef, c_1279, ((V)(1.05)))));
return o_1278;
return default;
}, 1, "build", true));
}
if (SEqS(st_1178, "papasan")) {
return Lit(ref _sh[161], _ln[161], ((V)(84D)), ((V)(80D)), ((V)(1D)), ((V)("sit")), Arr(Lit(ref _sh[155], _ln[155], ((V)(0D)), ((V)(6D)), ((V)(40D)))), Fn((V _arrowThis1305, int _argc1298, V P_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
IC[] _ic1307 = _ic;
V rt_1306 = default;
rt_1306 = ((V)("#c99a5a"));
return Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(4D)), met_1177, Call(mt_35, V.Undef, Lit(ref _sh[156], _ln[156], ((V)(18D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(4D)), ((V)(12D)), met_1177, Call(mt_35, V.Undef, Lit(ref _sh[157], _ln[157], ((V)(10D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(16D)), ((V)(2D)), ((V)(38D)), ((V)(22D)), rt_1306, Lit(ref _sh[158], _ln[158], ((V)(24D)), ((V)(34D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.32))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.72))), Arr(((V)(16D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(22D)), ((V)(0D)), ((V)(1D)))), ((V)("wood")))), Call(arcW_18, V.Undef, ((V)(0D)), ((V)(36D)), ((V)(2D)), ((V)(39D)), ((V)(35D)), ((V)(2.4)), ((V)(2.4)), ((V)(0D)), ((V)((2D * PI_32))), Call(shade_22, V.Undef, rt_1306, ((V)(0.8))), Lit(ref _sh[159], _ln[159], ((V)(24D)), ((V)("wood")))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(32D)), ((V)(4D)), ((V)(33D)), GetC(P_1304, "a", ref _ic1307[92]), Lit(ref _sh[160], _ln[160], ((V)(0.32)), ((V)(0.85)), ((V)(6D)), ((V)(22D)), ((V)(1D)), ((V)(0D)))), Call(pillowZ_21, V.Undef, ((V)(0D)), ((V)(40D)), ((V)((-18D))), ((V)(46D)), ((V)(22D)), ((V)(12D)), Call(shade_22, V.Undef, GetC(P_1304, "a", ref _ic1307[93]), ((V)(1.08)))));
return default;
}, 1, "build", true));
}
return Lit(ref _sh[169], _ln[169], ((V)(52D)), ((V)(52D)), ((V)("sit")), Arr(Lit(ref _sh[162], _ln[162], ((V)(0D)), ((V)(3D)), ((V)(46D)))), Fn((V _arrowThis1315, int _argc1308, V P_1314, V _a1311, V _a1312, V _a1313, V[] _rest1309) => {
MC[] _mc1331 = _mc;
IC[] _ic1332 = _ic;
V o_1316 = default;
double sh_1317 = 0;
o_1316 = Arr();
sh_1317 = 36D;
InvokeC(LG_1179, "forEach", ref _mc1331[181], Fn((V _arrowThis1329, int _argc1318, V _a1320, V _a1321, V _a1322, V _a1323, V[] _rest1319) => {
MC[] _mc1330 = _mc;
V x_1326 = default;
V z_1328 = default;
{ V _t1324 = ListOf(_a1320);
{ V _t1325 = GetIdx(_t1324, 0D);
x_1326 = _t1325; }
{ V _t1327 = GetIdx(_t1324, 1D);
z_1328 = _t1327; }
}
return PushC(o_1316, ref _mc1330[180], Call(cyl_14, V.Undef, x_1326, ((V)(0D)), z_1328, ((V)(2D)), ((V)(sh_1317)), met_1177, Call(mt_35, V.Undef, Lit(ref _sh[163], _ln[163], ((V)(8D))))));
}, 1, "", true));
Invoke(o_1316, "push", Call(slabX_17, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(17D)), ((V)(34D)), ((V)(1.6)), ((V)(1.6)), met_1177, Call(mt_35, V.Undef)), Call(slabX_17, V.Undef, ((V)(0D)), ((V)(10D)), ((V)((-17D))), ((V)(34D)), ((V)(1.6)), ((V)(1.6)), met_1177, Call(mt_35, V.Undef)), Call(box_12, V.Undef, ((V)(0D)), ((V)(sh_1317)), ((V)(2D)), ((V)(46D)), ((V)(4D)), ((V)(44D)), met_1177, Call(mt_35, V.Undef, Lit(ref _sh[164], _ln[164], ((V)(6D))))), Call(cush_13, V.Undef, ((V)(0D)), ((V)((sh_1317 + 3D))), ((V)(3D)), ((V)(44D)), ((V)(7D)), ((V)(42D)), GetC(P_1314, "a", ref _ic1332[94]), Lit(ref _sh[165], _ln[165], ((V)(12D)))), Call(cyl_14, V.Undef, ((V)((-18D))), ((V)((sh_1317 + 3D))), ((V)((-19D))), ((V)(1.8)), ((V)(34D)), met_1177, Call(mt_35, V.Undef, Lit(ref _sh[166], _ln[166], ((V)(6D))))), Call(cyl_14, V.Undef, ((V)(18D)), ((V)((sh_1317 + 3D))), ((V)((-19D))), ((V)(1.8)), ((V)(34D)), met_1177, Call(mt_35, V.Undef, Lit(ref _sh[167], _ln[167], ((V)(6D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)((sh_1317 + 12D))), ((V)((-19.5))), ((V)(44D)), ((V)(26D)), ((V)(4D)), GetC(P_1314, "a", ref _ic1332[95]), Lit(ref _sh[168], _ln[168], ((V)(10D)), ((V)(1D)))));
return o_1316;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic245[96]);
SetC(N_24, "barstool", Fn((V _arrowThis1340, int _argc1333, V S_1339, V _a1336, V _a1337, V _a1338, V[] _rest1334) => {
MC[] _mc1347 = _mc;
IC[] _ic1346 = _ic;
V k_1341 = default;
double h_1342 = 0;
V fl_1343 = default;
V met_1344 = default;
V LP_1345 = default;
k_1341 = GetC(S_1339, "k", ref _ic1346[97]);
h_1342 = 62D;
fl_1343 = InvokeC(NewRegExp(RX22, "levitat|hydraulic", ""), "test", ref _mc1347[182], GetC(S_1339, "nm", ref _ic1346[98]));
met_1344 = (SEqS(k_1341, "junk") ? ((V)("#7d7f84")) : (SEqS(k_1341, "cot") ? ((V)("#a86b36")) : (SEqS(k_1341, "mod") ? IRON_33 : (SEqS(k_1341, "royal") ? GOLD_28 : ((V)("#e9ecef"))))));
LP_1345 = Call(rep_36, V.Undef, ((V)(4D)), FnTup((V _arrowThis1355, int _argc1348, V i_1354, V _a1351, V _a1352, V _a1353, V[] _rest1349) => {
double t_1356 = 0;
t_1356 = ((((-7.5) + (90D * ToNum(i_1354))) * PI_32) / 180D);
return new Tup(((V)((13D * FdLibm.Cos(t_1356)))), ((V)((13D * FdLibm.Sin(t_1356)))));
return default;
}, 1, "", true));
return Lit(ref _sh[189], _ln[189], ((V)(44D)), ((V)(44D)), ((V)(1D)), ((V)("sit")), Arr(Lit(ref _sh[170], _ln[170], ((V)(0D)), ((V)(0D)), ((V)((h_1342 + (Truthy(fl_1343) ? 16D : 9D)))))), (Truthy(fl_1343) ? Call(bob_47, V.Undef, ((V)(4D)), ((V)(2.6))) : ((V)(""))), (Truthy(fl_1343) ? Arr(((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(0D))) : V.Null), Fn((V _arrowThis1364, int _argc1357, V P_1363, V _a1360, V _a1361, V _a1362, V[] _rest1358) => {
MC[] _mc1379 = _mc;
IC[] _ic1380 = _ic;
V o_1365 = default;
o_1365 = Arr();
if (Truthy(fl_1343)) {
Invoke(o_1365, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(17D)), ((V)(4D)), ((V)("#3a3c48")), Call(mt_35, V.Undef, Lit(ref _sh[171], _ln[171], ((V)(18D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(12D)), ((V)(1.2)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[172], _ln[172], ((V)(16D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(3.4)), ((V)(36D)), ((V)("#c9d0d6")), Call(mt_35, V.Undef, Lit(ref _sh[173], _ln[173], ((V)(10D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(24D)), ((V)(0D)), ((V)(6D)), ((V)(1.2)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[174], _ln[174], ((V)(12D)), ((V)(0.7))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((h_1342 + 4D))), ((V)(0D)), ((V)(14D)), ((V)(2D)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[175], _ln[175], ((V)(16D)), ((V)(0.6))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((h_1342 + 7D))), ((V)(0D)), ((V)(19D)), ((V)(9D)), ((V)("#f1eee8")), Lit(ref _sh[176], _ln[176], ((V)(18D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.92)))), ((V)(1D)))));
return o_1365;
}
InvokeC(LP_1345, "forEach", ref _mc1379[184], Fn((V _arrowThis1377, int _argc1366, V _a1368, V _a1369, V _a1370, V _a1371, V[] _rest1367) => {
MC[] _mc1378 = _mc;
V x_1374 = default;
V z_1376 = default;
{ V _t1372 = ListOf(_a1368);
{ V _t1373 = GetIdx(_t1372, 0D);
x_1374 = _t1373; }
{ V _t1375 = GetIdx(_t1372, 1D);
z_1376 = _t1375; }
}
return PushC(o_1365, ref _mc1378[183], Call(cyl_14, V.Undef, x_1374, ((V)(0D)), z_1376, ((V)((SEqS(k_1341, "royal") ? 1.9 : 2.2))), ((V)(h_1342)), met_1344, Call(mt_35, V.Undef, Lit(ref _sh[177], _ln[177], ((V)(8D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(h_1342)), ((V)(0D)), ((V)(1.05))))))));
}, 1, "", true));
InvokeC(o_1365, "push", ref _mc1379[185], Call(arcW_18, V.Undef, ((V)(0D)), ((V)((h_1342 * 0.32))), ((V)(0D)), ((V)(15D)), ((V)(15D)), ((V)(2D)), ((V)(2D)), ((V)(0D)), ((V)((2D * PI_32))), (SEqS(k_1341, "royal") ? GOLD_28 : met_1344), Call(mt_35, V.Undef, Lit(ref _sh[178], _ln[178], ((V)(18D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((h_1342 - 3D))), ((V)(0D)), ((V)(14D)), ((V)(3D)), met_1344, Call(mt_35, V.Undef, Lit(ref _sh[179], _ln[179], ((V)(16D))))));
if (SEqS(k_1341, "junk")) {
InvokeC(o_1365, "push", ref _mc1379[186], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(h_1342)), ((V)(0D)), ((V)(16D)), ((V)(4D)), ((V)("#8a8f94")), Call(mt_35, V.Undef, Lit(ref _sh[180], _ln[180], ((V)(16D))))), Call(ball_15, V.Undef, ((V)((-6D))), ((V)((h_1342 + 3.4))), ((V)(4D)), ((V)(2.4)), ((V)("#a0603a")), Lit(ref _sh[181], _ln[181], ((V)(0.3)), ((V)(3D)), ((V)(8D)))), Call(ball_15, V.Undef, ((V)(7D)), ((V)((h_1342 + 3.4))), ((V)((-3D))), ((V)(1.8)), ((V)("#a0603a")), Lit(ref _sh[182], _ln[182], ((V)(0.3)), ((V)(3D)), ((V)(8D)))));
} else {
if (SEqS(k_1341, "cot")) {
PushC(o_1365, ref _mc1379[187], Call(cyl_14, V.Undef, ((V)(0D)), ((V)(h_1342)), ((V)(0D)), ((V)(18D)), ((V)(6D)), ((V)("#b98a58")), Lit(ref _sh[183], _ln[183], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.96)))), ((V)("wood")))));
} else {
if (SEqS(k_1341, "royal")) {
InvokeSpread(o_1365, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)((h_1342 - 1D))), ((V)(0D)), ((V)(18D)), ((V)(2D)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[184], _ln[184], ((V)(16D)))))).Add(Call(cush_13, V.Undef, ((V)(0D)), ((V)(h_1342)), ((V)(0D)), ((V)(34D)), ((V)(10D)), ((V)(34D)), ((V)((Truthy(InvokeC(NewRegExp(RX23, "emerald", ""), "test", ref _mc1379[188], GetC(S_1339, "nm", ref _ic1380[99]))) ? "#1f6a4c" : "#7f2030"))), Lit(ref _sh[185], _ln[185], ((V)(15D))))).Spread(InvokeC(Arr(Arr(((V)((-7D))), ((V)((-7D)))), Arr(((V)(7D)), ((V)((-7D)))), Arr(((V)((-7D))), ((V)(7D))), Arr(((V)(7D)), ((V)(7D))), Arr(((V)(0D)), ((V)(0D)))), "map", ref _mc1379[189], Fn((V _arrowThis1392, int _argc1381, V _a1383, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {
V x_1389 = default;
V z_1391 = default;
{ V _t1387 = ListOf(_a1383);
{ V _t1388 = GetIdx(_t1387, 0D);
x_1389 = _t1388; }
{ V _t1390 = GetIdx(_t1387, 1D);
z_1391 = _t1390; }
}
return Call(ball_15, V.Undef, x_1389, ((V)((h_1342 + 9.4))), z_1391, ((V)(1.4)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[186], _ln[186], ((V)(3D)), ((V)(8D)))));
}, 1, "", true))).V);
} else {
InvokeSpread(o_1365, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(h_1342)), ((V)(1D)), ((V)(18D)), ((V)(5D)), (Truthy(InvokeC(NewRegExp(RX24, "leather|tractor", ""), "test", ref _mc1379[190], GetC(S_1339, "nm", ref _ic1380[101]))) ? ((V)("#a8592b")) : GetC(P_1363, "a", ref _ic1380[100])), Lit(ref _sh[187], _ln[187], ((V)(15D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.92)))), ((V)(1D))))).Spread(InvokeC(Arr(Arr(((V)((-6D))), ((V)(0D))), Arr(((V)(0D)), ((V)((-4D)))), Arr(((V)(6D)), ((V)(0D))), Arr(((V)(0D)), ((V)(5D)))), "map", ref _mc1379[191], Fn((V _arrowThis1404, int _argc1393, V _a1395, V _a1396, V _a1397, V _a1398, V[] _rest1394) => {
V x_1401 = default;
V z_1403 = default;
{ V _t1399 = ListOf(_a1395);
{ V _t1400 = GetIdx(_t1399, 0D);
x_1401 = _t1400; }
{ V _t1402 = GetIdx(_t1399, 1D);
z_1403 = _t1402; }
}
return Call(cyl_14, V.Undef, x_1401, ((V)((h_1342 + 5D))), Add(z_1403, ((V)(1D))), ((V)(1.4)), ((V)(0.4)), ((V)("#3a2a20")), Lit(ref _sh[188], _ln[188], ((V)(8D)), ((V)(1D))));
}, 1, "", true))).V);
}
}
}
return o_1365;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic245[102]);
SetC(N_24, "puffPouf", Fn((V _arrowThis1412, int _argc1405, V S_1411, V _a1408, V _a1409, V _a1410, V[] _rest1406) => {
return Lit(ref _sh[195], _ln[195], ((V)(72D)), ((V)(72D)), ((V)(1D)), ((V)("sit")), ((V)(1D)), Arr(Lit(ref _sh[190], _ln[190], ((V)(0D)), ((V)(0D)), ((V)(34D)))), Fn((V _arrowThis1421, int _argc1413, V p_1419, V s_1420, V _a1417, V _a1418, V[] _rest1414) => {
return Call(about_40, V.Undef, Call(p_1419, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(at_38, V.Undef, ((V)("scale")), ((V)("1 1;1.035 0.95;0.985 1.03;1 1")), ((V)(2.6))), s_1420);
}, 2, "wrap", true), Fn((V _arrowThis1429, int _argc1422, V P_1428, V _a1425, V _a1426, V _a1427, V[] _rest1423) => {
MC[] _mc1433 = _mc;
IC[] _ic1432 = _ic;
V c_1430 = default;
V o_1431 = default;
c_1430 = GetC(P_1428, "a", ref _ic1432[103]);
o_1431 = Arr(Call(ball_15, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(33D)), c_1430, Lit(ref _sh[191], _ln[191], ((V)(0.64)), ((V)(8D)), ((V)(22D)), ((V)(1D)), ((V)(0D)), ((V)("fab")))));
InvokeC(o_1431, "push", ref _mc1433[192], Call(arcW_18, V.Undef, ((V)(0D)), ((V)(20D)), ((V)(0D)), ((V)(33.4)), ((V)(33.4)), ((V)(1D)), ((V)(1.6)), ((V)(0D)), ((V)((2D * PI_32))), Call(shade_22, V.Undef, c_1430, ((V)(0.82))), Lit(ref _sh[192], _ln[192], ((V)(22D)), ((V)(1D)))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(40.6)), ((V)(0D)), ((V)(3.4)), Call(shade_22, V.Undef, c_1430, ((V)(0.72))), Lit(ref _sh[193], _ln[193], ((V)(0.5)), ((V)(3D)), ((V)(10D)))));
Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis1441, int _argc1434, V i_1440, V _a1437, V _a1438, V _a1439, V[] _rest1435) => {
MC[] _mc1443 = _mc;
double a_1442 = 0;
a_1442 = ((((ToNum(i_1440) / 6D) * 2D) * PI_32) + 0.3);
PushC(o_1431, ref _mc1443[193], Call(ball_15, V.Undef, ((V)((FdLibm.Cos(a_1442) * 15D))), ((V)(37.6)), ((V)((FdLibm.Sin(a_1442) * 15D))), ((V)(2D)), Call(shade_22, V.Undef, c_1430, ((V)(0.8))), Lit(ref _sh[194], _ln[194], ((V)(0.4)), ((V)(3D)), ((V)(8D)), ((V)(1D)))));
return default;
}, 1, "", true));
return o_1431;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic245[104]);
SetC(N_24, "calendar", Fn((V _arrowThis1451, int _argc1444, V S_1450, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
return Lit(ref _sh[201], _ln[201], ((V)(76D)), ((V)(6D)), ((V)("wall")), Fn((V _arrowThis1459, int _argc1452, V P_1458, V _a1455, V _a1456, V _a1457, V[] _rest1453) => {
return Arr(Call(slab_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1.6))), ((V)(72D)), ((V)(98D)), ((V)(1.6)), ((V)("#c49a62")), Lit(ref _sh[196], _ln[196], ((V)(1D)), ((V)("wood")))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(0.1)), ((V)(66D)), ((V)(90D)), ((V)(0.9)), ((V)("#fffdf6")), Lit(ref _sh[197], _ln[197], ((V)(1D)), ((V)("paint")))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(82D)), ((V)(1.1)), ((V)(66D)), ((V)(10D)), ((V)(0.5)), ((V)("#d9483b")), Lit(ref _sh[198], _ln[198], ((V)(1D)), ((V)(1D)))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(93D)), ((V)(1.6)), ((V)(2.6)), ((V)("#3f7fc8")), Lit(ref _sh[199], _ln[199], ((V)(3D)), ((V)(8D)))));
}, 1, "build", true), Fn((V _arrowThis1467, int _argc1460, V c_1466, V _a1463, V _a1464, V _a1465, V[] _rest1461) => {
MC[] _mc1479 = _mc;
IC[] _ic1478 = _ic;
V d_1468 = default;
V Y_1469 = default;
V Mo_1470 = default;
V td_1471 = default;
V f0_1472 = default;
V nd_1473 = default;
V mk_1474 = default;
V MN_1475 = default;
V WD_1476 = default;
JsStrBuf g_1477 = null;
d_1468 = New(GV("Date", ref _ic1478[105]));
Y_1469 = InvokeC(d_1468, "getFullYear", ref _mc1479[194]);
Mo_1470 = InvokeC(d_1468, "getMonth", ref _mc1479[195]);
td_1471 = InvokeC(d_1468, "getDate", ref _mc1479[196]);
f0_1472 = InvokeC(New(GV("Date", ref _ic1478[106]), Y_1469, Mo_1470, ((V)(1D))), "getDay", ref _mc1479[197]);
nd_1473 = InvokeC(New(GV("Date", ref _ic1478[107]), Y_1469, Add(Mo_1470, ((V)(1D))), ((V)(0D))), "getDate", ref _mc1479[198]);
mk_1474 = New(GV("Set", ref _ic1478[111]), InvokeC(InvokeC(InvokeC(((V)(ToStrS((GetC(S_1450, "ex", ref _ic1478[110]) is var _t1480 && Truthy(_t1480) ? _t1480 : ((V)("")))))), "split", ref _mc1479[199], ((V)(","))), "filter", ref _mc1479[200], GV("Boolean", ref _ic1478[109])), "map", ref _mc1479[201], GV("Number", ref _ic1478[108])));
MN_1475 = GetK(Arr(((V)("JANUARY")), ((V)("FEBRUARY")), ((V)("MARCH")), ((V)("APRIL")), ((V)("MAY")), ((V)("JUNE")), ((V)("JULY")), ((V)("AUGUST")), ((V)("SEPTEMBER")), ((V)("OCTOBER")), ((V)("NOVEMBER")), ((V)("DECEMBER"))), Mo_1470);
WD_1476 = GetK(Arr(((V)("Sun")), ((V)("Mon")), ((V)("Tue")), ((V)("Wed")), ((V)("Thu")), ((V)("Fri")), ((V)("Sat"))), InvokeC(d_1468, "getDay", ref _mc1479[202]));
g_1477 = new JsStrBuf(JsStrBuf.Begin().S("<text x=\"0\" y=\"7.4\" text-anchor=\"middle\" font-family=\"Georgia, serif\" font-weight=\"700\" font-size=\"5.6\" fill=\"#ffffff\">").V(MN_1475).S(" ").V(Y_1469).S("</text>").End());
InvokeC(InvokeC(((V)("SMTWTFS")), "split", ref _mc1479[203], ((V)(""))), "forEach", ref _mc1479[204], Fn((V _arrowThis1489, int _argc1481, V w_1487, V i_1488, V _a1485, V _a1486, V[] _rest1482) => {
return ((V)(g_1477.S("<text x=\"").V(Call(f1_23, V.Undef, ((V)(((-28.3) + (ToNum(i_1488) * 9.43)))))).S("\" y=\"15.6\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3.6\" fill=\"").S((Truthy(i_1488) ? "#6b4426" : "#d9483b")).S("\">").V(w_1487).S("</text>").Str));
}, 2, "", true));
{
double i_1490 = 0;
i_1490 = 0D;
while (true) {
if (!(Lt(((V)(i_1490)), nd_1473))) break;
V cell_1492 = default;
V cx_1493 = default;
double cy_1494 = 0;
double day_1495 = 0;
cell_1492 = Add(f0_1472, ((V)(i_1490)));
cx_1493 = Call(f1_23, V.Undef, ((V)(((-28.3) + ((ToNum(cell_1492) % 7D) * 9.43)))));
cy_1494 = (23D + (System.Math.Floor((ToNum(cell_1492) / 7D)) * 9.6));
day_1495 = (i_1490 + 1D);
if (SEqN(td_1471, day_1495)) {
g_1477.S("<circle cx=\"").V(cx_1493).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((cy_1494 - 1.3))))).S("\" r=\"4.2\" fill=\"#d9483b\">").V(Call(an_37, V.Undef, ((V)("r")), ((V)("4.2;4.8;4.2")), ((V)(1.6)))).S("</circle>");
}
g_1477.S("<text x=\"").V(cx_1493).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(cy_1494)))).S("\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3.8\" fill=\"").S((SEqN(td_1471, day_1495) ? "#ffffff" : "#3b2614")).S("\">").N(day_1495).S("</text>");
if (Lt(((V)(day_1495)), td_1471)) {
g_1477.S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(cx_1493) - 3D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((cy_1494 - 4.4))))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(cx_1493) + 3D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((cy_1494 + 1.4))))).S("M").V(Call(f1_23, V.Undef, ((V)((ToNum(cx_1493) + 3D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((cy_1494 - 4.4))))).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(cx_1493) - 3D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((cy_1494 + 1.4))))).S("\" stroke=\"#d9483b\" stroke-width=\"0.7\" opacity=\"0.55\"/>");
}
if (Truthy(InvokeC(mk_1474, "has", ref _mc1479[205], ((V)(day_1495))))) {
g_1477.S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(cx_1493) + 3.3))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((cy_1494 - 4.2))))).S("\" r=\"1.7\" fill=\"#3f9a5a\" stroke=\"#ffffff\" stroke-width=\"0.4\"/>");
}
i_1490++;
}
}
g_1477.S("<text x=\"0\" y=\"86\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3.8\" fill=\"#8a5a34\">Today \u00b7 ").V(WD_1476).S(" ").V(td_1471).S("</text>");
return Lit(ref _sh[200], _ln[200], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_1466, "p", ref _ic1478[112]), ((V)(1.1)), ((V)(92D)))).S("\">").S(g_1477.Str).S("</g>").End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic245[113]);
PAINT_56 = Arr(((V)("Sunset Sea")), ((V)("Starry Swirl")), ((V)("Flower Garden")), ((V)("Squish Portrait")), ((V)("Abstract Flow")));
SetC(N_24, "masterpiece", Fn((V _arrowThis1503, int _argc1496, V S_1502, V _a1499, V _a1500, V _a1501, V[] _rest1497) => {
return Lit(ref _sh[211], _ln[211], ((V)(130D)), ((V)(12D)), ((V)("wall")), Fn((V _arrowThis1511, int _argc1504, V P_1510, V _a1507, V _a1508, V _a1509, V[] _rest1505) => {
MC[] _mc1526 = _mc;
V o_1512 = default;
o_1512 = Arr(Call(slab_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-2.4))), ((V)(126D)), ((V)(100D)), ((V)(5D)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[202], _ln[202], ((V)(3D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(1.2)), ((V)(112D)), ((V)(86D)), ((V)(1.4)), Call(shade_22, V.Undef, GOLD_28, ((V)(0.82))), Call(mt_35, V.Undef, Lit(ref _sh[203], _ln[203], ((V)(2D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(2.2)), ((V)(104D)), ((V)(78D)), ((V)(0.6)), ((V)("#2a2440")), Lit(ref _sh[204], _ln[204], ((V)(1D)), ((V)(1D)))));
InvokeC(Arr(Arr(((V)((-60D))), ((V)(2D))), Arr(((V)(60D)), ((V)(2D))), Arr(((V)((-60D))), ((V)(96D))), Arr(((V)(60D)), ((V)(96D)))), "forEach", ref _mc1526[207], Fn((V _arrowThis1524, int _argc1513, V _a1515, V _a1516, V _a1517, V _a1518, V[] _rest1514) => {
MC[] _mc1525 = _mc;
V x_1521 = default;
V y_1523 = default;
{ V _t1519 = ListOf(_a1515);
{ V _t1520 = GetIdx(_t1519, 0D);
x_1521 = _t1520; }
{ V _t1522 = GetIdx(_t1519, 1D);
y_1523 = _t1522; }
}
return PushC(o_1512, ref _mc1525[206], Call(ball_15, V.Undef, x_1521, ((V)((ToNum(y_1523) - 3D))), ((V)(2.4)), ((V)(4.4)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[205], _ln[205], ((V)(4D)), ((V)(10D))))));
}, 1, "", true));
InvokeC(o_1512, "push", ref _mc1526[208], Call(ball_15, V.Undef, ((V)(0D)), ((V)(95D)), ((V)(2.6)), ((V)(5D)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[206], _ln[206], ((V)(2.4)), ((V)(0.7)), ((V)(4D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(100D)), ((V)(2D)), ((V)(3D)), ((V)(7D)), ((V)(6D)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[207], _ln[207], ((V)(1D))))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)(106D)), ((V)(7D)), ((V)(56D)), ((V)(4.4)), ((V)(5D)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[208], _ln[208], ((V)(2D))))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)(105.4)), ((V)(9.6)), ((V)(50D)), ((V)(1D)), ((V)(1D)), ((V)("#fff1b0")), Call(em_26, V.Undef, Lit(ref _sh[209], _ln[209], ((V)(0.5))))));
return o_1512;
return default;
}, 1, "build", true), Fn((V _arrowThis1534, int _argc1527, V c_1533, V _a1530, V _a1531, V _a1532, V[] _rest1528) => {
MC[] _mc1540 = _mc;
IC[] _ic1539 = _ic;
double sty_1535 = 0;
V id_1536 = default;
V R_1537 = default;
JsStrBuf g_1538 = null;
sty_1535 = ((double)(ToInt32(Max(0D, ToNum(InvokeC(PAINT_56, "indexOf", ref _mc1540[209], GetC(S_1502, "st", ref _ic1539[114]))))) | ToInt32(0D)));
id_1536 = ((V)(JsStrBuf.Begin().S("mp").N(sty_1535).End()));
R_1537 = Call(rng_55, V.Undef, Add(GetC(GetC(S_1502, "row", ref _ic1539[115]), "id", ref _ic1539[116]), ((V)(sty_1535))));
g_1538 = JsStrBuf.Local(JsStrBuf.Begin().S("<clipPath id=\"").V(id_1536).S("\"><rect x=\"-52\" y=\"0\" width=\"104\" height=\"78\"/></clipPath><g clip-path=\"url(#").V(id_1536).S(")\">").End());
if ((sty_1535 == 0D)) {
g_1538.S("<defs><linearGradient id=\"").V(id_1536).S("s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd27a\"/><stop offset=\"0.6\" stop-color=\"#ff8a5a\"/><stop offset=\"1\" stop-color=\"#8a5ab0\"/></linearGradient></defs><rect x=\"-52\" y=\"0\" width=\"104\" height=\"50\" fill=\"url(#").V(id_1536).S("s)\"/>").S("<circle cx=\"14\" cy=\"38\" r=\"11\" fill=\"#fff1b0\">").V(Call(an_37, V.Undef, ((V)("r")), ((V)("11;12.6;11")), ((V)(4D)))).S("</circle>").V(InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis1548, int _argc1541, V i_1547, V _a1544, V _a1545, V _a1546, V[] _rest1542) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").N(((-30D) + (ToNum(i_1547) * 30D))).S("\" cy=\"").N((10D + (ToNum(i_1547) * 5D))).S("\" rx=\"13\" ry=\"3.6\" fill=\"#ffe6c4\" opacity=\"0.8\">").V(Call(at_38, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").N((8D + (ToNum(i_1547) * 3D))).S(" 0;0 0").End())), ((V)((9D + (ToNum(i_1547) * 2D)))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc1540[210], ((V)("")))).S("<rect x=\"-52\" y=\"46\" width=\"104\" height=\"32\" fill=\"#2f5f9a\"/><path d=\"M8 47h12l-2 4h-8Z\" fill=\"#ffd27a\" opacity=\"0.8\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.5;0.95;0.5")), ((V)(2D)))).S("</path>").V(InvokeC(Call(rep_36, V.Undef, ((V)(4D)), Fn((V _arrowThis1556, int _argc1549, V i_1555, V _a1552, V _a1553, V _a1554, V[] _rest1550) => {
MC[] _mc1565 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(InvokeC(Call(rep_36, V.Undef, ((V)(10D)), Fn((V _arrowThis1564, int _argc1557, V j_1563, V _a1560, V _a1561, V _a1562, V[] _rest1558) => {
return ((V)(JsStrBuf.Begin().S((Truthy(j_1563) ? "" : JsStrBuf.Begin().S("M-76 ").N((52D + (ToNum(i_1555) * 7D))).End())).S("q6 -").N((2D + (ToNum(i_1555) % 2D))).S(" 12 0t12 0").End()));
}, 1, "", true)), "join", ref _mc1565[211], ((V)("")))).S("\" fill=\"none\" stroke=\"").V(GetK(Arr(((V)("#9fd2f2")), ((V)("#cfe8f2")), ((V)("#6ac8ff")), ((V)("#ffffff"))), i_1555)).S("\" stroke-width=\"1.5\" opacity=\"0.85\">").V(Call(at_38, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").N((NumTruthy((ToNum(i_1555) % 2D)) ? 24D : (-24D))).S(" 0").End())), ((V)((2.6 + (ToNum(i_1555) * 0.6)))))).S("</path>").End()));
}, 1, "", true)), "join", ref _mc1540[212], ((V)(""))));
} else {
if ((sty_1535 == 1D)) {
g_1538.S("<rect x=\"-52\" y=\"0\" width=\"104\" height=\"78\" fill=\"#1d2f6a\"/>").V(InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis1573, int _argc1566, V i_1572, V _a1569, V _a1570, V _a1571, V[] _rest1567) => {
V x_1574 = default;
V y_1575 = default;
V r_1576 = default;
x_1574 = GetK(Arr(((V)((-24D))), ((V)(10D)), ((V)(34D))), i_1572);
y_1575 = GetK(Arr(((V)(22D)), ((V)(16D)), ((V)(34D))), i_1572);
r_1576 = GetK(Arr(((V)(14D)), ((V)(10D)), ((V)(8D))), i_1572);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_1574).S(" ").V(y_1575).S(")\"><g>").V(Call(at_38, V.Undef, ((V)("rotate")), ((V)(string.Concat((NumTruthy((ToNum(i_1572) % 2D)) ? "360" : "0"), ";", (NumTruthy((ToNum(i_1572) % 2D)) ? "0" : "360")))), ((V)((12D + (ToNum(i_1572) * 4D)))))).S("<path d=\"M-").V(r_1576).S(" 0a").V(r_1576).S(" ").V(r_1576).S(" 0 1 1 ").N((2D * ToNum(r_1576))).S(" 0a").N((ToNum(r_1576) * 0.7)).S(" ").N((ToNum(r_1576) * 0.7)).S(" 0 1 1 -").N((ToNum(r_1576) * 1.4)).S(" 0\" fill=\"none\" stroke=\"").V(GetK(Arr(((V)("#9fd2f2")), ((V)("#ffd66b")), ((V)("#cfe8f2"))), i_1572)).S("\" stroke-width=\"2.4\" stroke-dasharray=\"5 3\" opacity=\"0.9\"/></g></g>").End()));
return default;
}, 1, "", true)), "join", ref _mc1540[213], ((V)("")))).V(InvokeC(Call(rep_36, V.Undef, ((V)(12D)), Fn((V _arrowThis1584, int _argc1577, V i_1583, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(((-48D) + (ToNum(Call(R_1537, V.Undef)) * 96D)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)((4D + (ToNum(Call(R_1537, V.Undef)) * 40D)))))).S("\" r=\"1.4\" fill=\"#fff4b0\">").V(Call(an_37, V.Undef, ((V)("r")), ((V)("0.8;2;0.8")), ((V)((1.4 + ((ToNum(i_1583) % 4D) * 0.4)))), ((V)(((-ToNum(i_1583)) * 0.3))))).S("</circle>").End()));
}, 1, "", true)), "join", ref _mc1540[214], ((V)("")))).S("<circle cx=\"38\" cy=\"10\" r=\"7\" fill=\"#ffe680\"/><circle cx=\"41\" cy=\"8\" r=\"6\" fill=\"#1d2f6a\"/><path d=\"M-52 78V58Q-30 48 -8 58T40 54T52 60V78Z\" fill=\"#16233f\"/>").S("<g transform=\"translate(-34 78)\"><g>").V(Call(at_38, V.Undef, ((V)("rotate")), ((V)("-4;4;-4")), ((V)(5D)))).S("<path d=\"M-5 0Q-8 -30 0 -54Q8 -30 5 0Z\" fill=\"#14301e\"/></g></g>");
} else {
if ((sty_1535 == 2D)) {
g_1538.S("<rect x=\"-52\" y=\"0\" width=\"104\" height=\"44\" fill=\"#bfe4f2\"/><rect x=\"-52\" y=\"40\" width=\"104\" height=\"38\" fill=\"#6aa65a\"/><ellipse cx=\"-20\" cy=\"40\" rx=\"44\" ry=\"8\" fill=\"#7fbf64\"/>").V(InvokeC(Call(rep_36, V.Undef, ((V)(9D)), Fn((V _arrowThis1592, int _argc1585, V i_1591, V _a1588, V _a1589, V _a1590, V[] _rest1586) => {
MC[] _mc1605 = _mc;
double x_1593 = 0;
double y_1594 = 0;
double h_1595 = 0;
V col_1596 = default;
x_1593 = ((-46D) + (ToNum(i_1591) * 11.5));
y_1594 = (58D + ((ToNum(i_1591) % 3D) * 6D));
h_1595 = (14D + ((ToNum(i_1591) % 3D) * 5D));
col_1596 = GetIdx(Arr(((V)("#f2c94c")), ((V)("#ef8f7f")), ((V)("#b9a6e0")), ((V)("#ffffff")), ((V)("#e88a3a"))), (ToNum(i_1591) % 5D));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").N(x_1593).S(" ").N(y_1594).S(")\"><g>").V(Call(at_38, V.Undef, ((V)("rotate")), ((V)("-7;7;-7")), ((V)((2.6 + ((ToNum(i_1591) % 3D) * 0.5)))), ((V)(((-ToNum(i_1591)) * 0.4))))).S("<path d=\"M0 0V-").N(h_1595).S("\" stroke=\"#3f7a3a\" stroke-width=\"1.2\"/>").V(InvokeC(Call(rep_36, V.Undef, ((V)(5D)), Fn((V _arrowThis1604, int _argc1597, V j_1603, V _a1600, V _a1601, V _a1602, V[] _rest1598) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)((FdLibm.Cos((ToNum(j_1603) * 1.256)) * 3D))))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(((-h_1595) + (FdLibm.Sin((ToNum(j_1603) * 1.256)) * 3D)))))).S("\" r=\"2.4\" fill=\"").V(col_1596).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc1605[215], ((V)("")))).S("<circle cx=\"0\" cy=\"-").N(h_1595).S("\" r=\"1.6\" fill=\"#8a5a34\"/></g></g>").End()));
return default;
}, 1, "", true)), "join", ref _mc1540[216], ((V)("")))).S("<g><animateMotion dur=\"7s\" repeatCount=\"indefinite\" path=\"M-40 30Q-10 6 14 26T44 18Q20 40 -40 30Z\"/><path d=\"M0 0l-4 -3v6Z M0 0l4 -3v6Z\" fill=\"#ffd66b\"><animateTransform attributeName=\"transform\" type=\"scale\" values=\"1 1;0.3 1;1 1\" dur=\"0.3s\" repeatCount=\"indefinite\"/></path></g><circle cx=\"38\" cy=\"10\" r=\"6\" fill=\"#fff1b0\"/>");
} else {
if ((sty_1535 == 3D)) {
g_1538.S("<rect x=\"-52\" y=\"0\" width=\"104\" height=\"78\" fill=\"#e9c98a\"/><ellipse cx=\"0\" cy=\"40\" rx=\"50\" ry=\"40\" fill=\"#f6dfaa\" opacity=\"0.6\"/>").S("<g><animateTransform attributeName=\"transform\" type=\"translate\" values=\"0 0;0 -1.4;0 0\" dur=\"2.4s\" repeatCount=\"indefinite\"/><path d=\"M-30 80Q-34 30 0 24Q34 30 30 80Z\" fill=\"#9fdcc4\"/><ellipse cx=\"0\" cy=\"38\" rx=\"26\" ry=\"22\" fill=\"#a9e4cc\"/><path d=\"M-20 22l-6 -12l12 6Z M20 22l6 -12l-12 6Z\" fill=\"#a9e4cc\"/>").V(InvokeC(InvokeC(Arr(((V)("-9")), ((V)("9"))), "map", ref _mc1540[217], Fn((V _arrowThis1613, int _argc1606, V x_1612, V _a1609, V _a1610, V _a1611, V[] _rest1607) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_1612).S("\" cy=\"36\" rx=\"3.4\" ry=\"4.2\" fill=\"#2a1a10\">").V(Call(an_37, V.Undef, ((V)("ry")), ((V)("4.2;4.2;0.4;4.2")), ((V)(4D)), ((V)(0D)), ((V)("0;0.9;0.95;1")))).S("</ellipse><circle cx=\"").N((ToNum(x_1612) + 1.2)).S("\" cy=\"34.4\" r=\"1.2\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc1540[218], ((V)("")))).S("<ellipse cx=\"-15\" cy=\"44\" rx=\"4\" ry=\"2.4\" fill=\"#ef8f7f\" opacity=\"0.7\"/><ellipse cx=\"15\" cy=\"44\" rx=\"4\" ry=\"2.4\" fill=\"#ef8f7f\" opacity=\"0.7\"/><path d=\"M-4 45Q0 49 4 45\" fill=\"none\" stroke=\"#2a1a10\" stroke-width=\"1.2\" stroke-linecap=\"round\"/></g>").V(InvokeC(Call(rep_36, V.Undef, ((V)(5D)), Fn((V _arrowThis1621, int _argc1614, V i_1620, V _a1617, V _a1618, V _a1619, V[] _rest1615) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((-46D) + (ToNum(i_1620) * 22D))).S(" ").N((6D + ((ToNum(i_1620) % 2D) * 8D))).S("l1.4 3l3 1.4l-3 1.4l-1.4 3l-1.4 -3l-3 -1.4l3 -1.4Z\" fill=\"#fffaf1\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;1;0")), ((V)(2D)), ((V)(((-ToNum(i_1620)) * 0.4))))).S("</path>").End()));
}, 1, "", true)), "join", ref _mc1540[219], ((V)(""))));
} else {
g_1538.S("<rect x=\"-52\" y=\"0\" width=\"104\" height=\"78\" fill=\"#2a2440\"/>").V(InvokeC(Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis1629, int _argc1622, V i_1628, V _a1625, V _a1626, V _a1627, V[] _rest1623) => {
MC[] _mc1634 = _mc;
double x_1630 = 0;
double y_1631 = 0;
double r_1632 = 0;
V cs_1633 = default;
x_1630 = ((-40D) + (ToNum(Call(R_1537, V.Undef)) * 80D));
y_1631 = (10D + (ToNum(Call(R_1537, V.Undef)) * 58D));
r_1632 = (14D + (ToNum(Call(R_1537, V.Undef)) * 14D));
cs_1633 = InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(NE_27, "slice", ref _mc1634[221], ((V)((ToNum(i_1628) % 6D)))), "concat", ref _mc1634[222], InvokeC(NE_27, "slice", ref _mc1634[220], ((V)(0D)), ((V)((ToNum(i_1628) % 6D))))), "slice", ref _mc1634[223], ((V)(0D)), ((V)(4D))), "concat", ref _mc1634[224], GetIdx(NE_27, (ToNum(i_1628) % 6D))), "join", ref _mc1634[225], ((V)(";")));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, ((V)(x_1630)))).S("\" cy=\"").V(Call(f1_23, V.Undef, ((V)(y_1631)))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)(r_1632)))).S("\" opacity=\"0.72\" fill=\"").V(GetIdx(NE_27, (ToNum(i_1628) % 6D))).S("\">").V(Call(an_37, V.Undef, ((V)("fill")), cs_1633, Add(((V)(8D)), i_1628))).V(Call(at_38, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R_1537, V.Undef)) - 0.5) * 30D))))).S(" ").V(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R_1537, V.Undef)) - 0.5) * 20D))))).S(";0 0").End())), ((V)((6D + (ToNum(i_1628) * 1.3)))))).S("</circle>").End()));
return default;
}, 1, "", true)), "join", ref _mc1540[226], ((V)("")))).S("<path d=\"M-52 60Q-20 20 10 50T52 30\" fill=\"none\" stroke=\"#fffaf1\" stroke-width=\"2\" opacity=\"0.6\" stroke-dasharray=\"120\" stroke-dashoffset=\"120\">").V(Call(an_37, V.Undef, ((V)("stroke-dashoffset")), ((V)("120;0;-120")), ((V)(6D)))).S("</path>");
}
}
}
}
g_1538.V(InvokeC(Call(rep_36, V.Undef, ((V)(14D)), Fn((V _arrowThis1642, int _argc1635, V i_1641, V _a1638, V _a1639, V _a1640, V[] _rest1636) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)(((-52D) + (ToNum(i_1641) * 8D)))))).S(" 0l-6 78\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.05\"/>").End()));
}, 1, "", true)), "join", ref _mc1540[227], ((V)("")))).S("<defs><linearGradient id=\"").V(id_1536).S("h\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\" gradientTransform=\"translate(-1 0)\"><stop offset=\"0.4\" stop-color=\"#fff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff\" stop-opacity=\"0.22\"/><stop offset=\"0.6\" stop-color=\"#fff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-1 0;1 0;1 0\" keyTimes=\"0;0.4;1\" dur=\"7s\" repeatCount=\"indefinite\"/></linearGradient></defs><rect x=\"-52\" y=\"0\" width=\"104\" height=\"78\" fill=\"url(#").V(id_1536).S("h)\"/></g>");
return Lit(ref _sh[210], _ln[210], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_1533, "p", ref _ic1539[117]), ((V)(2.9)), ((V)(89D)))).S("\">").S(g_1538.Str).S("<path d=\"M-26 -14H26L44 24H-44Z\" fill=\"#fff6c8\" opacity=\"0.14\"/></g>").End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic245[118]);
SetC(N_24, "quote", Fn((V _arrowThis1650, int _argc1643, V S_1649, V _a1646, V _a1647, V _a1648, V[] _rest1644) => {
MC[] _mc1659 = _mc;
IC[] _ic1656 = _ic;
V k_1651 = default;
V t_1652 = default;
double W_1653 = 0;
double Hh_1654 = 0;
V wood_1655 = default;
k_1651 = GetC(S_1649, "k", ref _ic1656[119]);
t_1652 = InvokeC(((GetC(S_1649, "txt", ref _ic1656[120]) is var _t1657 && Truthy(_t1657) ? _t1657 : GetC(GetC(S_1649, "row", ref _ic1656[121]), "txt0", ref _ic1656[122])) is var _t1658 && Truthy(_t1658) ? _t1658 : ((V)("Home Sweet Home"))), "slice", ref _mc1659[228], ((V)(0D)), ((V)(26D)));
W_1653 = Min(236D, (40D + (ToNum(GetLen(t_1652)) * 8.6)));
Hh_1654 = 44D;
wood_1655 = ((SEqS(k_1651, "cot") || SEqS(k_1651, "retro")) ? V.True : V.False);
return Lit(ref _sh[222], _ln[222], ((V)((W_1653 + 10D))), ((V)(6D)), ((V)("wall")), Fn((V _arrowThis1667, int _argc1660, V P_1666, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
MC[] _mc1677 = _mc;
V o_1668 = default;
o_1668 = Arr();
if (SEqS(k_1651, "junk")) {
InvokeSpread(o_1668, "push", new ArrBuilder().Add(Call(slab_16, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(W_1653)), ((V)((Hh_1654 - 6D))), ((V)(0.8)), ((V)("#f4efe2")), Lit(ref _sh[212], _ln[212], ((V)(1D)), ((V)("paint"))))).Spread(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _mc1677[229], Fn((V _arrowThis1676, int _argc1669, V s_1675, V _a1672, V _a1673, V _a1674, V[] _rest1670) => {
return Call(slab_16, V.Undef, ((V)((ToNum(s_1675) * ((W_1653 / 2D) - 6D)))), ((V)((Hh_1654 - 8D))), ((V)(0.9)), ((V)(16D)), ((V)(7D)), ((V)(0.4)), ((V)("#f6efc8")), Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(0.85)), ((V)(1D))));
}, 1, "", true))).Add(Call(slab_16, V.Undef, ((V)(((W_1653 / 2D) - 10D))), ((V)(2D)), ((V)(0.9)), ((V)(14D)), ((V)(6D)), ((V)(0.4)), ((V)("#f6efc8")), Lit(ref _sh[214], _ln[214], ((V)(0D)), ((V)(0.85)), ((V)(1D))))).V);
} else {
if (Truthy(wood_1655)) {
InvokeC(o_1668, "push", ref _mc1677[230], Call(slab_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(W_1653)), ((V)(Hh_1654)), ((V)(4D)), ((V)("#a8794a")), Lit(ref _sh[215], _ln[215], ((V)(5D)), ((V)("wood")))), Call(ball_15, V.Undef, ((V)((((-W_1653) / 2D) + 8D))), ((V)((Hh_1654 - 7D))), ((V)(3.2)), ((V)(1.8)), ((V)("#6b6f74")), Call(mt_35, V.Undef, Lit(ref _sh[216], _ln[216], ((V)(3D)), ((V)(8D))))), Call(ball_15, V.Undef, ((V)(((W_1653 / 2D) - 8D))), ((V)((Hh_1654 - 7D))), ((V)(3.2)), ((V)(1.8)), ((V)("#6b6f74")), Call(mt_35, V.Undef, Lit(ref _sh[217], _ln[217], ((V)(3D)), ((V)(8D))))));
} else {
if (SEqS(k_1651, "candy")) {
InvokeSpread(o_1668, "push", new ArrBuilder().Add(Call(slab_16, V.Undef, ((V)(0D)), ((V)((-2D))), ((V)((-1D))), ((V)((W_1653 + 10D))), ((V)((Hh_1654 + 4D))), ((V)(1.6)), ((V)("#cfe8f2")), Lit(ref _sh[218], _ln[218], ((V)(8D)), ((V)(0.3)), ((V)("cer"))))).Spread(InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "map", ref _mc1677[231], Fn((V _arrowThis1689, int _argc1678, V _a1680, V _a1681, V _a1682, V _a1683, V[] _rest1679) => {
V a_1686 = default;
V b_1688 = default;
{ V _t1684 = ListOf(_a1680);
{ V _t1685 = GetIdx(_t1684, 0D);
a_1686 = _t1685; }
{ V _t1687 = GetIdx(_t1684, 1D);
b_1688 = _t1687; }
}
return Call(disc_19, V.Undef, ((V)((ToNum(a_1686) * (W_1653 / 2D)))), ((V)(((Hh_1654 / 2D) + (ToNum(b_1688) * ((Hh_1654 / 2D) - 4D))))), ((V)(0.6)), ((V)(2.2)), ((V)(2D)), CH_29, Call(mt_35, V.Undef));
}, 1, "", true))).V);
} else {
if (SEqS(k_1651, "royal")) {
InvokeSpread(o_1668, "push", new ArrBuilder().Spread(InvokeC(Arr(((V)(((-W_1653) / 3D))), ((V)(0D)), ((V)((W_1653 / 3D)))), "map", ref _mc1677[232], Fn((V _arrowThis1697, int _argc1690, V x_1696, V _a1693, V _a1694, V _a1695, V[] _rest1691) => {
return Call(ball_15, V.Undef, x_1696, ((V)(((Hh_1654 / 2D) + 3D))), ((V)((-0.6))), ((V)(1.4)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[219], _ln[219], ((V)(3D)), ((V)(8D)))));
}, 1, "", true))).V);
} else {
PushC(o_1668, ref _mc1677[233], Call(slab_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1.4))), ((V)(W_1653)), ((V)(Hh_1654)), ((V)(0.4)), ((V)("#ffffff")), Lit(ref _sh[220], _ln[220], ((V)(2D)), ((V)(0.04)), ((V)(1D)))));
}
}
}
}
return o_1668;
return default;
}, 1, "build", true), Fn((V _arrowThis1705, int _argc1698, V c_1704, V _a1701, V _a1702, V _a1703, V[] _rest1699) => {
IC[] _ic1712 = _ic;
double z_1706 = 0;
V fam_1707 = default;
double fs_1708 = 0;
V attr_1709 = default;
V g_1710 = default;
z_1706 = (Truthy(wood_1655) ? 3.2 : (SEqS(k_1651, "candy") ? 1D : 0.5));
fam_1707 = ((V)((SEqS(k_1651, "junk") ? "'Comic Sans MS', 'Marker Felt', cursive" : (Truthy(wood_1655) ? "Georgia, 'Times New Roman', serif" : "'Brush Script MT', 'Segoe Script', 'Lucida Handwriting', cursive"))));
fs_1708 = (Truthy((wood_1655 is var _t1711 && Truthy(_t1711) ? _t1711 : (SEqS(k_1651, "junk") ? V.True : V.False))) ? 17D : 24D);
attr_1709 = ((V)(JsStrBuf.Begin().S(" x=\"0\" y=\"").V(Call(f1_23, V.Undef, ((V)((fs_1708 * 0.34))))).S("\" text-anchor=\"middle\" font-family=\"").V(fam_1707).S("\" font-size=\"").N(fs_1708).S("\" textLength=\"").V(Call(f1_23, V.Undef, ((V)((W_1653 - 22D))))).S("\" lengthAdjust=\"spacingAndGlyphs\"").S((Truthy(wood_1655) ? " font-style=\"italic\" font-weight=\"700\"" : "")).End()));
g_1710 = V.Undef;
if (SEqS(k_1651, "candy")) {
g_1710 = ((V)(JsStrBuf.Begin().S("<g filter=\"url(#gw)\"><text").V(attr_1709).S(" fill=\"none\" stroke=\"#ffd66b\" stroke-width=\"2.6\">").V(Call(xe_46, V.Undef, t_1652)).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;1;0.55;1;1;0.7;1")), ((V)(5D)))).S("</text><text").V(attr_1709).S(" fill=\"none\" stroke=\"#fffaf1\" stroke-width=\"0.8\">").V(Call(xe_46, V.Undef, t_1652)).S("</text></g>").End()));
} else {
if (SEqS(k_1651, "royal")) {
g_1710 = ((V)(JsStrBuf.Begin().S("<text").V(attr_1709).S(" fill=\"none\" stroke=\"#8a6420\" stroke-width=\"2.8\">").V(Call(xe_46, V.Undef, t_1652)).S("</text><text").V(attr_1709).S(" fill=\"none\" stroke=\"").V(GOLD_28).S("\" stroke-width=\"1.6\">").V(Call(xe_46, V.Undef, t_1652)).S("</text>").End()));
} else {
g_1710 = ((V)(JsStrBuf.Begin().S("<text").V(attr_1709).S(" fill=\"").S((Truthy(wood_1655) ? "#fffaf1" : (SEqS(k_1651, "junk") ? "#2a1a10" : "#2c2d31"))).S("\"").S((SEqS(k_1651, "junk") ? " transform=\"rotate(-2)\"" : "")).S(">").V(Call(xe_46, V.Undef, t_1652)).S("</text>").End()));
}
}
return Lit(ref _sh[221], _ln[221], GLOW_48, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_1704, "p", ref _ic1712[123]), ((V)(z_1706)), ((V)((Hh_1654 / 2D))))).S("\">").V(g_1710).S("</g>").End())));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic245[124]);
SetC(N_24, "rsign", Fn((V _arrowThis1720, int _argc1713, V S_1719, V _a1716, V _a1717, V _a1718, V[] _rest1714) => {
MC[] _mc1726 = _mc;
IC[] _ic1725 = _ic;
V D_1721 = default;
V F_1722 = default;
V T_1723 = default;
V t_1724 = default;
D_1721 = InvokeC(GetC(X_9, "ARCH", ref _ic1725[125]), "sign", ref _mc1726[234], S_1719);
F_1722 = GetC(D_1721, "face", ref _ic1725[126]);
T_1723 = (GetK(GetC(X_9, "SIGNST", ref _ic1725[127]), GetC(S_1719, "st", ref _ic1725[128])) is var _t1727 && Truthy(_t1727) ? _t1727 : GetC(GetC(X_9, "SIGNST", ref _ic1725[129]), "card", ref _ic1725[130]));
t_1724 = InvokeC(((GetC(S_1719, "txt", ref _ic1725[131]) is var _t1728 && Truthy(_t1728) ? _t1728 : GetC(GetC(S_1719, "row", ref _ic1725[132]), "txt0", ref _ic1725[133])) is var _t1729 && Truthy(_t1729) ? _t1729 : ((V)("DANCE!"))), "slice", ref _mc1726[235], ((V)(0D)), ((V)(22D)));
SetC(D_1721, "fx", Fn((V _arrowThis1737, int _argc1730, V c_1736, V _a1733, V _a1734, V _a1735, V[] _rest1731) => {
MC[] _mc1745 = _mc;
IC[] _ic1744 = _ic;
double fs_1738 = 0;
V fam_1739 = default;
V fit_1740 = default;
V glow_1741 = default;
V attr_1742 = default;
JsStrBuf g_1743 = null;
fs_1738 = Min((ToNum(GetC(F_1722, "h", ref _ic1744[134])) * 0.66), ((ToNum(GetC(F_1722, "w", ref _ic1744[135])) * 1.7) / Max(4D, ToNum(GetLen(t_1724)))));
fam_1739 = InvokeC(GetC(T_1723, "ff", ref _ic1744[136]), "replace", ref _mc1745[236], NewRegExp(RX3, "\"", "g"), ((V)("'")));
fit_1740 = ((((ToNum(GetLen(t_1724)) * fs_1738) * ToNum(GetC(T_1723, "cw", ref _ic1744[137]))) > (ToNum(GetC(F_1722, "w", ref _ic1744[138])) * 0.92)) ? V.True : V.False);
glow_1741 = (((SEqS(GetC(S_1719, "st", ref _ic1744[139]), "neon") || SEqS(GetC(S_1719, "st", ref _ic1744[140]), "led")) || SEqS(GetC(S_1719, "st", ref _ic1744[141]), "marq")) ? V.True : V.False);
attr_1742 = ((V)(JsStrBuf.Begin().S(" x=\"0\" y=\"").V(Call(f1_23, V.Undef, ((V)((fs_1738 * 0.34))))).S("\" text-anchor=\"middle\" font-family=\"").V(fam_1739).S("\" font-size=\"").V(Call(f1_23, V.Undef, ((V)(fs_1738)))).S("\"").S((Truthy(fit_1740) ? JsStrBuf.Begin().S(" textLength=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetC(F_1722, "w", ref _ic1744[142])) * 0.92))))).S("\" lengthAdjust=\"spacingAndGlyphs\"").End() : "")).S((Truthy(GetC(T_1723, "rot", ref _ic1744[144])) ? JsStrBuf.Begin().S(" transform=\"rotate(").V(GetC(T_1723, "rot", ref _ic1744[143])).S(")\"").End() : "")).End()));
g_1743 = JsStrBuf.Local(JsStrBuf.Begin().S("<text").V(attr_1742).S(" fill=\"").V(GetC(T_1723, "col", ref _ic1744[145])).S("\">").V(Call(xe_46, V.Undef, t_1724)).S("</text>").End());
if (SEqS(GetC(S_1719, "st", ref _ic1744[146]), "neon")) {
g_1743.Set(JsStrBuf.Begin().S("<g filter=\"url(#gw)\"><text").V(attr_1742).S(" fill=\"none\" stroke=\"#ff4fd8\" stroke-width=\"2.2\">").V(Call(xe_46, V.Undef, t_1724)).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;1;0.5;1;1;1;0.75;1")), ((V)(4.6)))).S("</text><text").V(attr_1742).S(" fill=\"#ffffff\">").V(Call(xe_46, V.Undef, t_1724)).S("</text></g>").End());
}
if (SEqS(GetC(S_1719, "st", ref _ic1744[147]), "led")) {
g_1743.Set(JsStrBuf.Begin().S("<clipPath id=\"lc\"><rect x=\"").V(Call(f1_23, V.Undef, ((V)(((-ToNum(GetC(F_1722, "w", ref _ic1744[148]))) / 2D))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((-ToNum(GetC(F_1722, "h", ref _ic1744[149]))) / 2D))))).S("\" width=\"").V(Call(f1_23, V.Undef, GetC(F_1722, "w", ref _ic1744[150]))).S("\" height=\"").V(Call(f1_23, V.Undef, GetC(F_1722, "h", ref _ic1744[151]))).S("\"/></clipPath><g clip-path=\"url(#lc)\" filter=\"url(#gw)\"><g>").V(Call(at_38, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(f1_23, V.Undef, ((V)((-ToNum(GetC(F_1722, "w", ref _ic1744[152]))))))).S(" 0;").V(Call(f1_23, V.Undef, GetC(F_1722, "w", ref _ic1744[153]))).S(" 0;0 0").End())), ((V)(7D)), ((V)(0D)), ((V)("0;0.45;0.4501;1")))).S("<text x=\"0\" y=\"").V(Call(f1_23, V.Undef, ((V)((fs_1738 * 0.34))))).S("\" text-anchor=\"middle\" font-family=\"").V(fam_1739).S("\" font-size=\"").V(Call(f1_23, V.Undef, ((V)(fs_1738)))).S("\" fill=\"").V(GetC(T_1723, "col", ref _ic1744[154])).S("\" letter-spacing=\"2\">").V(Call(xe_46, V.Undef, t_1724)).S("</text></g></g>").End());
}
if (SEqS(GetC(S_1719, "st", ref _ic1744[155]), "marq")) {
g_1743.Set(JsStrBuf.Begin().S("<g>").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;0.86;1")), ((V)(1.2)))).S(g_1743.Str).S("</g>").End());
}
return Lit(ref _sh[223], _ln[223], (Truthy(glow_1741) ? GLOW_48 : ((V)(""))), ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_1736, "p", ref _ic1744[156]), Add(GetC(F_1722, "z", ref _ic1744[157]), ((V)(0.6))), GetC(F_1722, "y", ref _ic1744[158]))).S("\">").S(g_1743.Str).S("</g>").End())));
return default;
}, 1, "", true), ref _ic1725[159]);
return D_1721;
return default;
}, 1, "", true), ref _ic245[160]);
SetC(N_24, "dripCoffee", Fn((V _arrowThis1753, int _argc1746, V S_1752, V _a1749, V _a1750, V _a1751, V[] _rest1747) => {
return Lit(ref _sh[239], _ln[239], ((V)(48D)), ((V)(42D)), Fn((V _arrowThis1761, int _argc1754, V P_1760, V _a1757, V _a1758, V _a1759, V[] _rest1755) => {
MC[] _mc1766 = _mc;
IC[] _ic1765 = _ic;
V k_1762 = default;
V b_1763 = default;
V o_1764 = default;
k_1762 = GetC(S_1752, "k", ref _ic1765[161]);
b_1763 = (SEqS(k_1762, "junk") ? ((V)("#2f3034")) : (SEqS(k_1762, "cot") ? ((V)("#f1eee8")) : GetC(P_1760, "a", ref _ic1765[162])));
o_1764 = Arr();
Invoke(o_1764, "push", Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(2D)), ((V)(44D)), ((V)(7D)), ((V)(38D)), b_1763, Lit(ref _sh[224], _ln[224], ((V)(4D)), ((V)("paint")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(7D)), ((V)(8D)), ((V)(12.5)), ((V)(1.4)), ((V)("#1d1d20")), Call(mt_35, V.Undef, Lit(ref _sh[225], _ln[225], ((V)(18D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-13D))), ((V)(44D)), ((V)(66D)), ((V)(14D)), b_1763, Lit(ref _sh[226], _ln[226], ((V)(4D)), ((V)("paint")))), Call(box_12, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(44D)), ((V)(14D)), ((V)(40D)), b_1763, Lit(ref _sh[227], _ln[227], ((V)(5D)), ((V)(2D)), ((V)("paint")))), Call(slab_16, V.Undef, ((V)((-15D))), ((V)(18D)), ((V)((-5.6))), ((V)(7D)), ((V)(30D)), ((V)(0.6)), ((V)("#9fd2f2")), Lit(ref _sh[228], _ln[228], ((V)(2D)), ((V)(0.85)), ((V)(1D)))), Call(disc_19, V.Undef, ((V)(15D)), ((V)(4D)), ((V)(21.2)), ((V)(2.2)), ((V)(0.8)), ((V)("#ff4a3a")), Call(em_26, V.Undef)));
Invoke(o_1764, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(44D)), ((V)(8D)), ((V)(11D)), ((V)(8D)), ((V)("#3a3a3e")), Lit(ref _sh[229], _ln[229], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(8D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(8.6)), ((V)(8D)), ((V)(11.2)), ((V)(13D)), ((V)("#4a2a14")), Lit(ref _sh[230], _ln[230], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(10D)), ((V)(0D)), ((V)(1.04))), Arr(((V)(13D)), ((V)(0D)), ((V)(1D)))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(8.4)), ((V)(8D)), ((V)(12D)), ((V)(27D)), GL_31, Lit(ref _sh[231], _ln[231], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.92))), Arr(((V)(10D)), ((V)(0D)), ((V)(1.06))), Arr(((V)(20D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(27D)), ((V)(0D)), ((V)(0.86)))), ((V)(0.5)), ((V)("cer")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(8D)), ((V)(10.6)), ((V)(3D)), ((V)("#1d1d20")), Lit(ref _sh[232], _ln[232], ((V)(14D)))), Call(box_12, V.Undef, ((V)(14.5)), ((V)(14D)), ((V)(8D)), ((V)(3D)), ((V)(16D)), ((V)(4D)), ((V)("#1d1d20")), Lit(ref _sh[233], _ln[233], ((V)(1.4)))), Call(slabX_17, V.Undef, ((V)(12D)), ((V)(28D)), ((V)(8D)), ((V)(6D)), ((V)(2.4)), ((V)(3D)), ((V)("#1d1d20")), Lit(ref _sh[234], _ln[234], ((V)(1D)))), Call(slabX_17, V.Undef, ((V)(12D)), ((V)(13D)), ((V)(8D)), ((V)(6D)), ((V)(2.4)), ((V)(3D)), ((V)("#1d1d20")), Lit(ref _sh[235], _ln[235], ((V)(1D)))));
if (SEqS(k_1762, "junk")) {
InvokeC(o_1764, "push", ref _mc1766[237], Call(slab_16, V.Undef, ((V)(4D)), ((V)(13D)), ((V)(20.2)), ((V)(0.7)), ((V)(13D)), ((V)(0.3)), WH_30, Lit(ref _sh[236], _ln[236], ((V)(0D)), ((V)(1D)))), Call(slab_16, V.Undef, ((V)(6D)), ((V)(20D)), ((V)(19.8)), ((V)(0.6)), ((V)(6D)), ((V)(0.3)), WH_30, Lit(ref _sh[237], _ln[237], ((V)(0D)), ((V)(1D)), ((V)(0.8)))));
}
return o_1764;
return default;
}, 1, "build", true), Fn((V _arrowThis1774, int _argc1767, V c_1773, V _a1770, V _a1771, V _a1772, V[] _rest1768) => {
MC[] _mc1775 = _mc;
IC[] _ic1776 = _ic;
return Lit(ref _sh[238], _ln[238], ((V)(JsStrBuf.Begin().V(Add(Add(Call(drip_50, V.Undef, c_1773, ((V)(0D)), ((V)(43D)), ((V)(22D)), ((V)(8D)), ((V)("#5a3a20")), ((V)(0.8))), Call(drip_50, V.Undef, c_1773, ((V)(0D)), ((V)(43D)), ((V)(22D)), ((V)(8D)), ((V)("#5a3a20")), ((V)(0.8)), ((V)((-0.4))))), Call(steam_49, V.Undef, c_1773, ((V)(0D)), ((V)(37D)), ((V)(8D)), ((V)(0.8)), ((V)(3D))))).S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(InvokeC(c_1773, "p", ref _mc1775[238], ((V)(15D)), ((V)(4D)), ((V)(21.4))), 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(InvokeC(c_1773, "p", ref _mc1775[239], ((V)(15D)), ((V)(4D)), ((V)(21.4))), 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((2.6 * ToNum(GetC(c_1773, "k", ref _ic1776[163]))))))).S("\" fill=\"#ff4a3a\" opacity=\"0.3\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.1;0.5;0.1")), ((V)(1.6)))).S("</circle>").End())));
}, 1, "fx", true));
}, 1, "", true), ref _ic245[164]);
SetC(N_24, "podBrewer", Fn((V _arrowThis1784, int _argc1777, V S_1783, V _a1780, V _a1781, V _a1782, V[] _rest1778) => {
return Lit(ref _sh[253], _ln[253], ((V)(42D)), ((V)(50D)), Fn((V _arrowThis1792, int _argc1785, V P_1791, V _a1788, V _a1789, V _a1790, V[] _rest1786) => {
IC[] _ic1794 = _ic;
V b_1793 = default;
b_1793 = GetC(P_1791, "a", ref _ic1794[165]);
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(36D)), ((V)(6D)), ((V)(44D)), ((V)("#2c2d31")), Lit(ref _sh[240], _ln[240], ((V)(4D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-10D))), ((V)(36D)), ((V)(50D)), ((V)(24D)), b_1793, Lit(ref _sh[241], _ln[241], ((V)(6D)), ((V)(2D)), ((V)("paint")))), Call(box_12, V.Undef, ((V)(0D)), ((V)(56D)), ((V)((-4D))), ((V)(36D)), ((V)(10D)), ((V)(36D)), b_1793, Lit(ref _sh[242], _ln[242], ((V)(8D)), ((V)(3D)), ((V)("paint")))), Call(box_12, V.Undef, ((V)(0D)), ((V)(66D)), ((V)((-4D))), ((V)(30D)), ((V)(2D)), ((V)(28D)), Call(shade_22, V.Undef, b_1793, ((V)(1.15))), Lit(ref _sh[243], _ln[243], ((V)(6D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)((-26D))), ((V)(30D)), ((V)(46D)), ((V)(8D)), GL_31, Lit(ref _sh[244], _ln[244], ((V)(4D)), ((V)(0.5)), ((V)("cer")))), Call(box_12, V.Undef, ((V)(0D)), ((V)(7D)), ((V)((-26D))), ((V)(27D)), ((V)(32D)), ((V)(6D)), ((V)("#7ac8f0")), Lit(ref _sh[245], _ln[245], ((V)(3D)), ((V)(0.7)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(12D)), ((V)(30D)), ((V)(3D)), ((V)(18D)), ((V)("#3a3a3e")), Call(mt_35, V.Undef, Lit(ref _sh[246], _ln[246], ((V)(3D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(9D)), ((V)(3D)), ((V)(4D)), ((V)("#2c2d31")), Call(mt_35, V.Undef, Lit(ref _sh[247], _ln[247], ((V)(8D))))), Call(cyl_14, V.Undef, ((V)((-1D))), ((V)(9D)), ((V)(12D)), ((V)(7.5)), ((V)(13D)), WH_30, Lit(ref _sh[248], _ln[248], ((V)(14D)), ((V)("cer")))), Call(cyl_14, V.Undef, ((V)((-1D))), ((V)(21.4)), ((V)(12D)), ((V)(6.6)), ((V)(0.6)), ((V)("#5a3a20")), Lit(ref _sh[249], _ln[249], ((V)(14D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(8.5)), ((V)(13D)), ((V)(12D)), ((V)(3D)), ((V)(8D)), ((V)(2.4)), WH_30, Lit(ref _sh[250], _ln[250], ((V)(1.4)))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(2.4)), ((V)(22D)), ((V)(8D)), ((V)(0.6)), ((V)("#1d2030")), Lit(ref _sh[251], _ln[251], ((V)(3D)))), Call(disc_19, V.Undef, ((V)((-6D))), ((V)(46D)), ((V)(3.2)), ((V)(1.6)), ((V)(0.4)), ((V)("#6ac8ff")), Call(em_26, V.Undef)), Call(disc_19, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(3.2)), ((V)(1.6)), ((V)(0.4)), ((V)("#a6f06a")), Call(em_26, V.Undef)), Call(disc_19, V.Undef, ((V)(6D)), ((V)(46D)), ((V)(3.2)), ((V)(1.6)), ((V)(0.4)), ((V)("#ffd66b")), Call(em_26, V.Undef)));
return default;
}, 1, "build", true), Fn((V _arrowThis1802, int _argc1795, V c_1801, V _a1798, V _a1799, V _a1800, V[] _rest1796) => {
return Lit(ref _sh[252], _ln[252], Add(Add(Call(drip_50, V.Undef, c_1801, ((V)(0D)), ((V)(51D)), ((V)(22D)), ((V)(9D)), ((V)("#5a3a20")), ((V)(0.7))), Call(drip_50, V.Undef, c_1801, ((V)(0D)), ((V)(51D)), ((V)(22D)), ((V)(9D)), ((V)("#5a3a20")), ((V)(0.7)), ((V)((-0.35))))), Call(steam_49, V.Undef, c_1801, ((V)((-1D))), ((V)(23D)), ((V)(12D)), ((V)(0.7)), ((V)(2D)))));
}, 1, "fx", true));
}, 1, "", true), ref _ic245[166]);
SetC(N_24, "toaster", Fn((V _arrowThis1810, int _argc1803, V S_1809, V _a1806, V _a1807, V _a1808, V[] _rest1804) => {
IC[] _ic1819 = _ic;
V st_1811 = default;
V k_1812 = default;
V toast_1813 = default;
V L_1814 = default;
V KT_1815 = default;
V slice_1816 = default;
V sw_1817 = default;
V lever_1818 = default;
st_1811 = GetC(S_1809, "st", ref _ic1819[167]);
k_1812 = GetC(S_1809, "k", ref _ic1819[168]);
toast_1813 = (SEqS(st_1811, "pop") ? V.True : V.False);
L_1814 = ((V)("translate"));
KT_1815 = ((V)("0;0.1;0.16;0.68;0.73;0.8;1"));
slice_1816 = Fn((V _arrowThis1827, int _argc1820, V z_1826, V _a1823, V _a1824, V _a1825, V[] _rest1821) => {
return FnTup((V _arrowThis1834, int _argc1828, V _a1830, V _a1831, V _a1832, V _a1833, V[] _rest1829) => {
return new Tup(Call(slab_16, V.Undef, ((V)(0D)), ((V)(30.4)), z_1826, ((V)(28D)), ((V)(16D)), ((V)(3.6)), ((V)((Truthy(toast_1813) ? "#8a4a1e" : "#c88a46"))), Lit(ref _sh[254], _ln[254], ((V)(6D)), ((V)(0D)), ((V)("paint")))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(30.4)), Add(z_1826, ((V)(0.3))), ((V)(24.6)), ((V)(14D)), ((V)(3.8)), ((V)((Truthy(toast_1813) ? "#c47a3a" : "#f6e2b6"))), Lit(ref _sh[255], _ln[255], ((V)(5D)), ((V)(0D)), ((V)(1D)))));
}, 0, "", true);
}, 1, "", true);
sw_1817 = Fn((V _arrowThis1842, int _argc1835, V z_1841, V _a1838, V _a1839, V _a1840, V[] _rest1836) => {
return Fn((V _arrowThis1851, int _argc1843, V p_1849, V s_1850, V _a1847, V _a1848, V[] _rest1844) => {
V q_1852 = default;
q_1852 = Call(p_1849, V.Undef, ((V)(0D)), ((V)(30.4)), z_1841);
return (SEqS(st_1811, "in") ? Call(@fixed_41, V.Undef, q_1852, ((V)("scale(1 0.12)")), s_1850) : (SEqS(st_1811, "pop") ? Call(about_40, V.Undef, q_1852, Call(at_38, V.Undef, L_1814, ((V)("0 0;0 -6;0 0;0 0")), ((V)(1.6)), ((V)(0D)), ((V)("0;0.15;0.3;1"))), Call(@fixed_41, V.Undef, q_1852, ((V)("scale(1 1.25)")), s_1850)) : (Truthy(st_1811) ? s_1850 : Call(about_40, V.Undef, q_1852, Call(at_38, V.Undef, ((V)("scale")), ((V)("1 1;1 1;1 0.12;1 0.12;1 1.3;1 1;1 1")), ((V)(8D)), ((V)(0D)), KT_1815), s_1850))));
return default;
}, 2, "", true);
}, 1, "", true);
lever_1818 = Fn((V _arrowThis1861, int _argc1853, V p_1859, V s_1860, V _a1857, V _a1858, V[] _rest1854) => {
V dy_1862 = default;
dy_1862 = Call(f1_23, V.Undef, ((V)((ToNum(CallT(p_1859, V.Undef, ((V)(25D)), ((V)(8D)), ((V)(0D))).Get(1)) - ToNum(CallT(p_1859, V.Undef, ((V)(25D)), ((V)(20D)), ((V)(0D))).Get(1))))));
return (SEqS(st_1811, "in") ? ((V)(JsStrBuf.Begin().S("<g transform=\"translate(0 ").V(dy_1862).S(")\">").V(s_1860).S("</g>").End())) : (Truthy(st_1811) ? s_1860 : ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_38, V.Undef, L_1814, ((V)(JsStrBuf.Begin().S("0 0;0 0;0 ").V(dy_1862).S(";0 ").V(dy_1862).S(";0 0;0 0;0 0").End())), ((V)(8D)), ((V)(0D)), KT_1815)).V(s_1860).S("</g>").End()))));
return default;
}, 2, "", true);
return Lit(ref _sh[267], _ln[267], ((V)(54D)), ((V)(36D)), Arr(Lit(ref _sh[256], _ln[256], Call(slice_1816, V.Undef, ((V)((-5.5)))), Call(sw_1817, V.Undef, ((V)((-5.5))))), Lit(ref _sh[257], _ln[257], Call(slice_1816, V.Undef, ((V)(5.5))), Call(sw_1817, V.Undef, ((V)(5.5)))), Lit(ref _sh[259], _ln[259], FnTup((V _arrowThis1869, int _argc1863, V _a1865, V _a1866, V _a1867, V _a1868, V[] _rest1864) => {
return new Tup(Call(box_12, V.Undef, ((V)(25D)), ((V)(20D)), ((V)(0D)), ((V)(3D)), ((V)(3.4)), ((V)(9D)), ((V)("#2c2d31")), Lit(ref _sh[258], _ln[258], ((V)(1D)))));
}, 0, "build", true), lever_1818)), Fn((V _arrowThis1877, int _argc1870, V P_1876, V _a1873, V _a1874, V _a1875, V[] _rest1871) => {
IC[] _ic1879 = _ic;
V body_1878 = default;
body_1878 = ((SEqS(k_1812, "junk") || SEqS(k_1812, "mod")) ? CH_29 : GetC(P_1876, "a", ref _ic1879[169]));
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(48D)), ((V)(4D)), ((V)(30D)), ((V)("#2c2d31")), Lit(ref _sh[260], _ln[260], ((V)(10D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(50D)), ((V)(26D)), ((V)(32D)), body_1878, Call(mt_35, V.Undef, Lit(ref _sh[261], _ln[261], ((V)(12D)), ((V)(5D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)((-5.5))), ((V)(30D)), ((V)(0.5)), ((V)(4.6)), ((V)("#1d1d20")), Lit(ref _sh[262], _ln[262], ((V)(1.5)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(5.5)), ((V)(30D)), ((V)(0.5)), ((V)(4.6)), ((V)("#1d1d20")), Lit(ref _sh[263], _ln[263], ((V)(1.5)))), Call(slabX_17, V.Undef, ((V)(25.4)), ((V)(8D)), ((V)(0D)), ((V)(0.6)), ((V)(18D)), ((V)(3D)), ((V)("#1d1d20")), Lit(ref _sh[264], _ln[264], ((V)(1D)), ((V)(1D)))), Call(disc_19, V.Undef, ((V)((-12D))), ((V)(16D)), ((V)(16.2)), ((V)(3.4)), ((V)(1.6)), ((V)("#2c2d31"))), Call(disc_19, V.Undef, ((V)(12D)), ((V)(16D)), ((V)(16.2)), ((V)(2D)), ((V)(1D)), ((V)("#ff6a2a")), Call(em_26, V.Undef)), Call(slab_16, V.Undef, ((V)(0D)), ((V)(4.5)), ((V)(16.2)), ((V)(30D)), ((V)(3D)), ((V)(0.6)), Call(shade_22, V.Undef, body_1878, ((V)(0.8))), Lit(ref _sh[265], _ln[265], ((V)(1D)))));
return default;
}, 1, "build", true), Fn((V _arrowThis1887, int _argc1880, V c_1886, V _a1883, V _a1884, V _a1885, V[] _rest1881) => {
MC[] _mc1902 = _mc;
V gl_1888 = default;
gl_1888 = InvokeC(InvokeC(Arr(((V)((-5.5))), ((V)(5.5))), "map", ref _mc1902[244], Fn((V _arrowThis1896, int _argc1889, V z_1895, V _a1892, V _a1893, V _a1894, V[] _rest1890) => {
MC[] _mc1901 = _mc;
V a_1897 = default;
V b_1898 = default;
V e_1899 = default;
V d_1900 = default;
a_1897 = InvokeC(c_1886, "p", ref _mc1901[240], ((V)((-15D))), ((V)(30.6)), ((V)((ToNum(z_1895) - 2D))));
b_1898 = InvokeC(c_1886, "p", ref _mc1901[241], ((V)(15D)), ((V)(30.6)), ((V)((ToNum(z_1895) - 2D))));
e_1899 = InvokeC(c_1886, "p", ref _mc1901[242], ((V)(15D)), ((V)(30.6)), Add(z_1895, ((V)(2D))));
d_1900 = InvokeC(c_1886, "p", ref _mc1901[243], ((V)((-15D))), ((V)(30.6)), Add(z_1895, ((V)(2D))));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_39, V.Undef, a_1897)).S("L").V(Call(P2_39, V.Undef, b_1898)).S("L").V(Call(P2_39, V.Undef, e_1899)).S("L").V(Call(P2_39, V.Undef, d_1900)).S("Z\" fill=\"#ff7a2a\"").S((SEqS(st_1811, "in") ? JsStrBuf.Begin().S(" opacity=\"0.85\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.6;0.95;0.6")), ((V)(0.8)))).End() : (Truthy(st_1811) ? " opacity=\"0\">" : JsStrBuf.Begin().S(" opacity=\"0\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0;0;0.85;0.85;0;0;0")), ((V)(8D)), ((V)(0D)), KT_1815)).End()))).S("</path>").End()));
return default;
}, 1, "", true)), "join", ref _mc1902[245], ((V)("")));
return Lit(ref _sh[266], _ln[266], Add(gl_1888, (SEqS(st_1811, "pop") ? Add(Call(steam_49, V.Undef, c_1886, ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(0.6)), ((V)(3D))), InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis1910, int _argc1903, V i_1909, V _a1906, V _a1907, V _a1908, V[] _rest1904) => {
return Call(spark_51, V.Undef, c_1886, ((V)(((-10D) + (ToNum(i_1909) * 10D)))), ((V)((52D + ((ToNum(i_1909) % 2D) * 4D)))), ((V)(6D)), ((V)(0.7)), ((V)(((-ToNum(i_1909)) * 0.5))), ((V)("#fff1b0")));
}, 1, "", true)), "join", ref _mc1902[246], ((V)("")))) : ((V)("")))));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic245[170]);
SetC(N_24, "dish2", Fn((V _arrowThis1918, int _argc1911, V S_1917, V _a1914, V _a1915, V _a1916, V[] _rest1912) => {
MC[] _mc2002 = _mc;
IC[] _ic1937 = _ic;
V k_1919 = default;
V st_1920 = default;
V open_1921 = default;
V clean_1922 = default;
V wash_1923 = default;
V nm_1924 = default;
V dirty_1925 = default;
V mini_1926 = default;
V wood_1927 = default;
V plasma_1928 = default;
double Hh_1929 = 0;
double Wd_1930 = 0;
double Dd_1931 = 0;
double zf_1932 = 0;
V body_1933 = default;
V front_1934 = default;
V hd_1935 = default;
V fm_1936 = default;
k_1919 = GetC(S_1917, "k", ref _ic1937[171]);
st_1920 = (GetC(S_1917, "st", ref _ic1937[172]) is var _t1938 && Truthy(_t1938) ? _t1938 : ((V)("")));
open_1921 = ((SEqS(st_1920, "load") || SEqS(st_1920, "clean")) ? V.True : V.False);
clean_1922 = (SEqS(st_1920, "clean") ? V.True : V.False);
wash_1923 = (SEqS(st_1920, "wash") ? V.True : V.False);
nm_1924 = GetC(S_1917, "nm", ref _ic1937[173]);
dirty_1925 = FnTup((V _arrowThis1949, int _argc1939, V x_1945, V y_1946, V z_1947, V r_1948, V[] _rest1940) => {
return new Tup(Call(plate_53, V.Undef, x_1945, y_1946, z_1947, r_1948, ((V)("#f4f2ee"))), Call(ball_15, V.Undef, Add(x_1945, ((V)(0.9))), ((V)((ToNum(y_1946) - 2D))), Add(z_1947, ((V)(2D))), ((V)(2D)), ((V)("#a0703a")), Lit(ref _sh[268], _ln[268], ((V)(0.25)), ((V)(3D)), ((V)(8D)))), Call(ball_15, V.Undef, Add(x_1945, ((V)(0.9))), Add(y_1946, ((V)(3D))), ((V)((ToNum(z_1947) - 2.4))), ((V)(1.4)), ((V)("#7a8a3a")), Lit(ref _sh[269], _ln[269], ((V)(0.25)), ((V)(3D)), ((V)(8D)))));
}, 4, "", true);
if (SEqS(k_1919, "junk")) {
return Lit(ref _sh[276], _ln[276], ((V)(92D)), ((V)(40D)), Fn((V _arrowThis1957, int _argc1950, V P_1956, V _a1953, V _a1954, V _a1955, V[] _rest1951) => {
V o_1958 = default;
o_1958 = Arr(Call(box_12, V.Undef, ((V)((-22D))), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(14D)), ((V)(34D)), ((V)("#7fb8d8")), Lit(ref _sh[270], _ln[270], ((V)(6D)), ((V)("paint")))), Call(box_12, V.Undef, ((V)((-22D))), ((V)(11D)), ((V)(0D)), ((V)(35D)), ((V)(1D)), ((V)(29D)), ((V)((Truthy(wash_1923) ? "#e8f4fa" : "#bfe4f2"))), Lit(ref _sh[271], _ln[271], ((V)(5D)), ((V)(0.85)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(0D)), ((V)(40D)), ((V)(3D)), ((V)(32D)), ((V)("#f1eee8")), Lit(ref _sh[272], _ln[272], ((V)(3D)), ((V)("paint")))));
Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis1966, int _argc1959, V i_1965, V _a1962, V _a1963, V _a1964, V[] _rest1960) => {
MC[] _mc1967 = _mc;
return InvokeC(o_1958, "push", ref _mc1967[247], Call(cyl_14, V.Undef, ((V)(((22D - 16D) + (ToNum(i_1965) * 6.4)))), ((V)(3D)), ((V)((-12D))), ((V)(0.8)), ((V)(16D)), ((V)("#d8d2c6")), Lit(ref _sh[273], _ln[273], ((V)(6D)))), Call(cyl_14, V.Undef, ((V)(((22D - 16D) + (ToNum(i_1965) * 6.4)))), ((V)(3D)), ((V)(12D)), ((V)(0.8)), ((V)(9D)), ((V)("#d8d2c6")), Lit(ref _sh[274], _ln[274], ((V)(6D)))));
}, 1, "", true));
if (Truthy(clean_1922)) {
Call(rep_36, V.Undef, ((V)(4D)), Fn((V _arrowThis1975, int _argc1968, V i_1974, V _a1971, V _a1972, V _a1973, V[] _rest1969) => {
MC[] _mc1976 = _mc;
return PushC(o_1958, ref _mc1976[248], Call(plate_53, V.Undef, ((V)((10D + (ToNum(i_1974) * 7.6)))), ((V)(12D)), ((V)(0D)), ((V)(9D)), ((V)("#ffffff"))));
}, 1, "", true));
} else {
Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis1984, int _argc1977, V i_1983, V _a1980, V _a1981, V _a1982, V[] _rest1978) => {
return InvokeSpread(o_1958, "push", new ArrBuilder().Spread(Call(dirty_1925, V.Undef, ((V)(((-32D) + (ToNum(i_1983) * 9D)))), ((V)(13D)), ((V)(0D)), ((V)(9D)))).V);
}, 1, "", true));
}
return o_1958;
return default;
}, 1, "build", true), Fn((V _arrowThis1992, int _argc1985, V c_1991, V _a1988, V _a1989, V _a1990, V[] _rest1986) => {
MC[] _mc2001 = _mc;
return Lit(ref _sh[275], _ln[275], Add((Truthy(wash_1923) ? Call(bubbles_52, V.Undef, c_1991, ((V)((-22D))), ((V)(12D)), ((V)(4D)), ((V)(30D)), ((V)(9D))) : ((V)(""))), (Truthy(clean_1922) ? InvokeC(Call(rep_36, V.Undef, ((V)(4D)), Fn((V _arrowThis2000, int _argc1993, V i_1999, V _a1996, V _a1997, V _a1998, V[] _rest1994) => {
return Call(spark_51, V.Undef, c_1991, ((V)((10D + (ToNum(i_1999) * 7.6)))), ((V)((18D + ((ToNum(i_1999) % 2D) * 5D)))), ((V)(6D)), ((V)(0.8)), ((V)(((-ToNum(i_1999)) * 0.45))));
}, 1, "", true)), "join", ref _mc2001[249], ((V)(""))) : ((V)("")))));
}, 1, "fx", true));
}
mini_1926 = InvokeC(NewRegExp(RX25, "countertop|portable|mini", ""), "test", ref _mc2002[250], nm_1924);
wood_1927 = InvokeC(NewRegExp(RX26, "wood-panel|integrated", ""), "test", ref _mc2002[251], nm_1924);
plasma_1928 = InvokeC(NewRegExp(RX27, "plasma|robotic", ""), "test", ref _mc2002[252], nm_1924);
Hh_1929 = (Truthy(mini_1926) ? 46D : 80D);
Wd_1930 = (Truthy(mini_1926) ? 48D : 60D);
Dd_1931 = (Truthy(mini_1926) ? 42D : 56D);
zf_1932 = (Dd_1931 / 2D);
body_1933 = ((V)((Truthy(plasma_1928) ? "#2a2630" : (Truthy(wood_1927) ? "#a86b36" : "#c9d3d8"))));
front_1934 = ((V)((Truthy(plasma_1928) ? "#3a3448" : (Truthy(wood_1927) ? "#b8794a" : "#d5dde2"))));
hd_1935 = (Truthy(plasma_1928) ? ((V)("#8fe8ff")) : (Truthy(wood_1927) ? GOLD_28 : CH_29));
fm_1936 = ((V)((Truthy(wood_1927) ? "wood" : (Truthy(plasma_1928) ? "paint" : "metal"))));
return Lit(ref _sh[294], _ln[294], ((V)((Wd_1930 + 4D))), ((V)((Dd_1931 + (Truthy(open_1921) ? 50D : 0D)))), (Truthy(wash_1923) ? Call(at_38, V.Undef, ((V)("translate")), ((V)("0 0;0.7 0;-0.7 0;0 0")), ((V)(0.22))) : ((V)(""))), Fn((V _arrowThis2010, int _argc2003, V P_2009, V _a2006, V _a2007, V _a2008, V[] _rest2004) => {
MC[] _mc2012 = _mc;
V o_2011 = default;
o_2011 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Wd_1930)), ((V)(Hh_1929)), ((V)(Dd_1931)), body_1933, Lit(ref _sh[277], _ln[277], ((V)(3D)), ((V)(2D)), fm_1936)), Call(slab_16, V.Undef, ((V)(0D)), ((V)((Hh_1929 - 9D))), ((V)((zf_1932 + 0.3))), ((V)((Wd_1930 - 4D))), ((V)(7D)), ((V)(0.8)), ((V)((Truthy(plasma_1928) ? "#16131c" : "#3e4046"))), Lit(ref _sh[278], _ln[278], ((V)(2D)))));
if (!(Truthy(open_1921))) {
InvokeC(o_2011, "push", ref _mc2012[253], Call(slab_16, V.Undef, ((V)(0D)), ((V)(3D)), ((V)((zf_1932 + 0.4))), ((V)((Wd_1930 - 3D))), ((V)((Hh_1929 - 14D))), ((V)(1.6)), front_1934, Lit(ref _sh[279], _ln[279], ((V)(2D)), fm_1936)), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((Hh_1929 - 19D))), ((V)((zf_1932 + 3D))), ((V)((Wd_1930 * 0.7))), ((V)(2.6)), ((V)(2.6)), hd_1935, (Truthy(plasma_1928) ? Call(em_26, V.Undef, Lit(ref _sh[280], _ln[280], ((V)(1.3)))) : Call(mt_35, V.Undef, Lit(ref _sh[281], _ln[281], ((V)(1.3)))))));
if (Truthy(wood_1927)) {
InvokeC(o_2011, "push", ref _mc2012[254], Call(slabX_17, V.Undef, ((V)(0D)), ((V)((Hh_1929 * 0.45))), ((V)((zf_1932 + 2.2))), ((V)((Wd_1930 - 4D))), ((V)(0.8)), ((V)(0.6)), Call(shade_22, V.Undef, front_1934, ((V)(0.7))), Lit(ref _sh[282], _ln[282], ((V)(1D)))), Call(slabX_17, V.Undef, ((V)(0D)), ((V)((Hh_1929 * 0.3))), ((V)((zf_1932 + 3D))), ((V)((Wd_1930 * 0.6))), ((V)(2.4)), ((V)(2.4)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[283], _ln[283], ((V)(1.2))))));
}
if (Truthy((plasma_1928 is var _t2013 && !Truthy(_t2013) ? _t2013 : wash_1923))) {
PushC(o_2011, ref _mc2012[255], Call(slab_16, V.Undef, ((V)(0D)), ((V)(10D)), ((V)((zf_1932 + 2.1))), ((V)((Wd_1930 - 16D))), ((V)((Hh_1929 - 30D))), ((V)(0.4)), ((V)("#b48cff")), Call(em_26, V.Undef, Lit(ref _sh[284], _ln[284], ((V)(6D)), ((V)(0.7))))));
}
if (!(Truthy(st_1920))) {
Call(rep_36, V.Undef, ((V)(4D)), Fn((V _arrowThis2021, int _argc2014, V i_2020, V _a2017, V _a2018, V _a2019, V[] _rest2015) => {
MC[] _mc2022 = _mc;
return PushC(o_2011, ref _mc2022[256], Call(cyl_14, V.Undef, ((V)((-6D))), ((V)((Hh_1929 + (ToNum(i_2020) * 2D)))), ((V)((-4D))), ((V)(10D)), ((V)(1.6)), ((V)("#f4f2ee")), Lit(ref _sh[285], _ln[285], ((V)(16D)), ((V)("cer")))));
}, 1, "", true));
InvokeC(o_2011, "push", ref _mc2012[257], Call(ball_15, V.Undef, ((V)((-9D))), ((V)((Hh_1929 + 8D))), ((V)((-2D))), ((V)(2.6)), ((V)("#a0703a")), Lit(ref _sh[286], _ln[286], ((V)(0.4)), ((V)(3D)), ((V)(8D)))), Call(ball_15, V.Undef, ((V)((-2D))), ((V)((Hh_1929 + 8D))), ((V)((-7D))), ((V)(2D)), ((V)("#7a8a3a")), Lit(ref _sh[287], _ln[287], ((V)(0.4)), ((V)(3D)), ((V)(8D)))), Call(cyl_14, V.Undef, ((V)(12D)), ((V)(Hh_1929)), ((V)(4D)), ((V)(4D)), ((V)(8D)), ((V)("#cfe8f2")), Lit(ref _sh[288], _ln[288], ((V)(10D)), ((V)(0.8)))));
}
} else {
InvokeC(o_2011, "push", ref _mc2012[258], Call(slab_16, V.Undef, ((V)(0D)), ((V)(5D)), ((V)((zf_1932 + 0.2))), ((V)((Wd_1930 - 6D))), ((V)((Hh_1929 - 16D))), ((V)(0.6)), ((V)("#2c3238")), Lit(ref _sh[289], _ln[289], ((V)(1D)), ((V)(1D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((zf_1932 + 25D))), ((V)((Wd_1930 - 3D))), ((V)(2.4)), ((V)(48D)), front_1934, Lit(ref _sh[290], _ln[290], ((V)(2D)), fm_1936)), Call(box_12, V.Undef, ((V)(0D)), ((V)(4.4)), ((V)((zf_1932 + 22D))), ((V)((Wd_1930 - 10D))), ((V)(8D)), ((V)(38D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, Lit(ref _sh[291], _ln[291], ((V)(2D)), ((V)(0.55))))));
Call(rep_36, V.Undef, ((V)((Truthy(mini_1926) ? 3D : 5D))), Fn((V _arrowThis2030, int _argc2023, V i_2029, V _a2026, V _a2027, V _a2028, V[] _rest2024) => {
MC[] _mc2032 = _mc;
double x_2031 = 0;
x_2031 = (((-((Truthy(mini_1926) ? 3D : 5D) - 1D)) * 4.5) + (ToNum(i_2029) * 9D));
if (Truthy(clean_1922)) {
PushC(o_2011, ref _mc2032[259], Call(plate_53, V.Undef, ((V)(x_2031)), ((V)(13D)), ((V)((zf_1932 + 22D))), ((V)(8D)), ((V)("#ffffff"))));
} else {
InvokeSpread(o_2011, "push", new ArrBuilder().Spread(Call(dirty_1925, V.Undef, ((V)(x_2031)), ((V)(13D)), ((V)((zf_1932 + 22D))), ((V)(8D)))).V);
}
return default;
}, 1, "", true));
}
if (Truthy(plasma_1928)) {
InvokeC(o_2011, "push", ref _mc2012[260], Call(cyl_14, V.Undef, ((V)(((Wd_1930 / 2D) - 10D))), ((V)(Hh_1929)), ((V)((((-Dd_1931) / 2D) + 10D))), ((V)(5D)), ((V)(4D)), ((V)("#3a3448")), Call(mt_35, V.Undef, Lit(ref _sh[292], _ln[292], ((V)(12D))))), Call(box_12, V.Undef, ((V)(((Wd_1930 / 2D) - 10D))), ((V)((Hh_1929 + 4D))), ((V)((((-Dd_1931) / 2D) + 10D))), ((V)(3D)), ((V)(18D)), ((V)(3D)), ((V)("#c9d0d6")), Call(mt_35, V.Undef)), Call(box_12, V.Undef, ((V)(((Wd_1930 / 2D) - 18D))), ((V)((Hh_1929 + 20D))), ((V)((((-Dd_1931) / 2D) + 10D))), ((V)(18D)), ((V)(3D)), ((V)(3D)), ((V)("#c9d0d6")), Call(mt_35, V.Undef)), Call(ball_15, V.Undef, ((V)(((Wd_1930 / 2D) - 27D))), ((V)((Hh_1929 + 18D))), ((V)((((-Dd_1931) / 2D) + 10D))), ((V)(3D)), ((V)("#8fe8ff")), Call(em_26, V.Undef)));
}
return o_2011;
return default;
}, 1, "build", true), Fn((V _arrowThis2040, int _argc2033, V c_2039, V _a2036, V _a2037, V _a2038, V[] _rest2034) => {
MC[] _mc2044 = _mc;
IC[] _ic2045 = _ic;
V q_2041 = default;
V col_2042 = default;
JsStrBuf f_2043 = null;
q_2041 = InvokeC(c_2039, "p", ref _mc2044[261], ((V)(((Wd_1930 / 2D) - 8D))), ((V)((Hh_1929 - 5.5))), ((V)((zf_1932 + 1.4))));
col_2042 = ((V)((Truthy(wash_1923) ? "#6ac8ff" : (Truthy(clean_1922) ? "#a6f06a" : (Truthy(open_1921) ? "#ffd66b" : "#a6f06a")))));
f_2043 = JsStrBuf.Local(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_23, V.Undef, GetI(q_2041, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_2041, 1))).S("\" r=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(GetC(c_2039, "k", ref _ic2045[174]))))))).S("\" fill=\"").V(col_2042).S("\">").V((Truthy((wash_1923 is var _t2046 && Truthy(_t2046) ? _t2046 : (!(Truthy(st_1920)) ? V.True : V.False))) ? Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)((Truthy(wash_1923) ? 0.6 : 2.4)))) : ((V)("")))).S("</circle>").End());
if (Truthy(wash_1923)) {
f_2043.V(Add(Call(bubbles_52, V.Undef, c_2039, ((V)(0D)), ((V)((Hh_1929 - 14D))), ((V)((zf_1932 + 2D))), ((V)((Wd_1930 - 10D))), ((V)(10D))), Call(steam_49, V.Undef, c_2039, ((V)(0D)), ((V)(Hh_1929)), ((V)(0D)), ((V)(0.8)), ((V)(3D)))));
}
if (Truthy(clean_1922)) {
f_2043.V(Add(InvokeC(Call(rep_36, V.Undef, ((V)(5D)), Fn((V _arrowThis2054, int _argc2047, V i_2053, V _a2050, V _a2051, V _a2052, V[] _rest2048) => {
return Call(spark_51, V.Undef, c_2039, ((V)(((-18D) + (ToNum(i_2053) * 9D)))), ((V)((20D + ((ToNum(i_2053) % 2D) * 4D)))), ((V)((zf_1932 + 24D))), ((V)(0.9)), ((V)(((-ToNum(i_2053)) * 0.35))));
}, 1, "", true)), "join", ref _mc2044[262], ((V)(""))), Call(steam_49, V.Undef, c_2039, ((V)(0D)), ((V)(22D)), ((V)((zf_1932 + 22D))), ((V)(0.7)), ((V)(3D)))));
}
return Lit(ref _sh[293], _ln[293], ((V)(f_2043.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic245[175]);
PASTEL_57 = Arr(Lit(ref _sh[295], _ln[295], ((V)("Mint")), ((V)("#9fdcc4"))), Lit(ref _sh[296], _ln[296], ((V)("Butter")), ((V)("#f2dc8a"))), Lit(ref _sh[297], _ln[297], ((V)("Sky")), ((V)("#9fc8ec"))), Lit(ref _sh[298], _ln[298], ((V)("Lavender")), ((V)("#c3b2e8"))), Lit(ref _sh[299], _ln[299], ((V)("Cream")), ((V)("#f1e8d6"))));
SetC(N_24, "standMixer", Fn((V _arrowThis2062, int _argc2055, V S_2061, V _a2058, V _a2059, V _a2060, V[] _rest2056) => {
return Lit(ref _sh[316], _ln[316], ((V)(100D)), ((V)(52D)), Fn((V _arrowThis2070, int _argc2063, V P_2069, V _a2066, V _a2067, V _a2068, V[] _rest2064) => {
IC[] _ic2073 = _ic;
V a_2071 = default;
V o_2072 = default;
a_2071 = GetC(P_2069, "a", ref _ic2073[176]);
o_2072 = Arr();
Invoke(o_2072, "push", Call(box_12, V.Undef, ((V)((-22D))), ((V)(0D)), ((V)(2D)), ((V)(30D)), ((V)(7D)), ((V)(42D)), a_2071, Lit(ref _sh[300], _ln[300], ((V)(10D)), ((V)(3D)), ((V)("paint")))), Call(box_12, V.Undef, ((V)((-22D))), ((V)(7D)), ((V)((-14D))), ((V)(15D)), ((V)(38D)), ((V)(12D)), a_2071, Lit(ref _sh[301], _ln[301], ((V)(7D)), ((V)("paint")))), Call(solid_11, V.Undef, Lit(ref _sh[302], _ln[302], ((V)("z")), ((V)("el")), Arr(((V)((-22D))), ((V)(50D))), ((V)(11D)), ((V)(10D)), ((V)(16D)), Arr(Arr(((V)((-20D))), ((V)(3D)), ((V)(0.75))), Arr(((V)((-17D))), ((V)(0D)), ((V)(0.95))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(2D)), ((V)(0.85))), Arr(((V)(14D)), ((V)(5D)), ((V)(0.55)))), a_2071, ((V)(1D)))), Call(solid_11, V.Undef, Lit(ref _sh[303], _ln[303], ((V)("z")), ((V)("el")), Arr(((V)((-22D))), ((V)(50D))), ((V)(11.5)), ((V)(10.5)), ((V)(16D)), Arr(Arr(((V)((-4D))), ((V)(0D))), Arr(((V)((-1.6))), ((V)(0D)))), CH_29, ((V)("metal")))), Call(cyl_14, V.Undef, ((V)((-22D))), ((V)(7D)), ((V)(8D)), ((V)(12D)), ((V)(17D)), CH_29, Call(mt_35, V.Undef, Lit(ref _sh[304], _ln[304], ((V)(16D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(3D)), ((V)(0D)), ((V)(0.85))), Arr(((V)(17D)), ((V)(0D)), ((V)(1.08))))))), Call(cyl_14, V.Undef, ((V)((-22D))), ((V)(23.4)), ((V)(8D)), ((V)(12.4)), ((V)(0.8)), ((V)("#f4e2b8")), Lit(ref _sh[305], _ln[305], ((V)(16D)), ((V)(1D)))), Call(cyl_14, V.Undef, ((V)((-22D))), ((V)(24D)), ((V)(8D)), ((V)(1.4)), ((V)(16D)), CH_29, Call(mt_35, V.Undef, Lit(ref _sh[306], _ln[306], ((V)(6D))))), Call(box_12, V.Undef, ((V)((-13D))), ((V)(40D)), ((V)((-14D))), ((V)(4D)), ((V)(3D)), ((V)(8D)), CH_29, Call(mt_35, V.Undef, Lit(ref _sh[307], _ln[307], ((V)(1D))))));
Invoke(o_2072, "push", Call(box_12, V.Undef, ((V)(24D)), ((V)(0D)), ((V)(0D)), ((V)(24D)), ((V)(15D)), ((V)(24D)), ((V)("#f1eee8")), Lit(ref _sh[308], _ln[308], ((V)(5D)), ((V)(2D)), ((V)("paint")))), Call(disc_19, V.Undef, ((V)(19D)), ((V)(7D)), ((V)(12.2)), ((V)(1.8)), ((V)(0.8)), ((V)("#3a3a3e"))), Call(disc_19, V.Undef, ((V)(24D)), ((V)(7D)), ((V)(12.2)), ((V)(1.8)), ((V)(0.8)), ((V)("#3a3a3e"))), Call(disc_19, V.Undef, ((V)(29D)), ((V)(7D)), ((V)(12.2)), ((V)(1.8)), ((V)(0.8)), ((V)("#ff6a4a")), Call(em_26, V.Undef)), Call(cyl_14, V.Undef, ((V)(24D)), ((V)(15D)), ((V)(0D)), ((V)(9D)), ((V)(4D)), a_2071, Lit(ref _sh[309], _ln[309], ((V)(14D)))), Call(cyl_14, V.Undef, ((V)(24D)), ((V)(19.6)), ((V)(0D)), ((V)(9D)), ((V)(19D)), ((V)("#f2b04a")), Lit(ref _sh[310], _ln[310], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(19D)), ((V)(0D)), ((V)(1.02)))))), Call(cyl_14, V.Undef, ((V)(24D)), ((V)(19D)), ((V)(0D)), ((V)(9.5)), ((V)(32D)), GL_31, Lit(ref _sh[311], _ln[311], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(32D)), ((V)(0D)), ((V)(1.12)))), ((V)(0.45)), ((V)("cer")))), Call(cyl_14, V.Undef, ((V)(24D)), ((V)(51D)), ((V)(0D)), ((V)(10.8)), ((V)(4D)), ((V)("#2c2d31")), Lit(ref _sh[312], _ln[312], ((V)(14D)))), Call(cyl_14, V.Undef, ((V)(24D)), ((V)(55D)), ((V)(0D)), ((V)(3D)), ((V)(3D)), ((V)("#3a3a3e")), Lit(ref _sh[313], _ln[313], ((V)(8D)))), Call(box_12, V.Undef, ((V)(34.5)), ((V)(28D)), ((V)(0D)), ((V)(3D)), ((V)(16D)), ((V)(4D)), GL_31, Lit(ref _sh[314], _ln[314], ((V)(1.4)), ((V)(0.6)))));
return o_2072;
return default;
}, 1, "build", true), Fn((V _arrowThis2081, int _argc2074, V c_2080, V _a2077, V _a2078, V _a2079, V[] _rest2075) => {
MC[] _mc2087 = _mc;
IC[] _ic2088 = _ic;
V w_2082 = default;
V u_2083 = default;
V v_2084 = default;
V whisk_2085 = default;
V vort_2086 = default;
w_2082 = InvokeC(c_2080, "p", ref _mc2087[263], ((V)((-22D))), ((V)(30D)), ((V)(8D)));
u_2083 = GetC(c_2080, "k", ref _ic2088[177]);
v_2084 = InvokeC(c_2080, "p", ref _mc2087[264], ((V)(24D)), ((V)(33D)), ((V)(0D)));
whisk_2085 = InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis2096, int _argc2089, V i_2095, V _a2092, V _a2093, V _a2094, V[] _rest2090) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(w_2082, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(w_2082, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(u_2083)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((7D * ToNum(u_2083)))))).S("\" fill=\"none\" stroke=\"#c9d3d8\" stroke-width=\"0.9\">").V(Call(an_37, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((5D * ToNum(u_2083)))))).S(";").V(Call(f1_23, V.Undef, ((V)((0.4 * ToNum(u_2083)))))).S(";").V(Call(f1_23, V.Undef, ((V)((5D * ToNum(u_2083)))))).End())), ((V)(0.3)), ((V)(((-ToNum(i_2095)) * 0.1))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc2087[265], ((V)("")));
vort_2086 = InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis2104, int _argc2097, V i_2103, V _a2100, V _a2101, V _a2102, V[] _rest2098) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(v_2084, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetI(v_2084, 1), ((V)(((ToNum(i_2103) * 4D) * ToNum(u_2083))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)(((6D - (ToNum(i_2103) * 1.5)) * ToNum(u_2083)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_2083)))))).S("\" fill=\"none\" stroke=\"#fff1c4\" stroke-width=\"0.9\" opacity=\"0.8\">").V(Call(an_37, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)(((6D - (ToNum(i_2103) * 1.5)) * ToNum(u_2083)))))).S(";").V(Call(f1_23, V.Undef, ((V)((1D * ToNum(u_2083)))))).S(";").V(Call(f1_23, V.Undef, ((V)(((6D - (ToNum(i_2103) * 1.5)) * ToNum(u_2083)))))).End())), ((V)(0.4)), ((V)(((-ToNum(i_2103)) * 0.13))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc2087[266], ((V)("")));
return Lit(ref _sh[315], _ln[315], Add(Add(whisk_2085, vort_2086), Call(bubbles_52, V.Undef, c_2080, ((V)(24D)), ((V)(22D)), ((V)(2D)), ((V)(12D)), ((V)(5D)), ((V)("#fff1c4")))));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic245[178]);
SetC(N_24, "espresso", Fn((V _arrowThis2112, int _argc2105, V S_2111, V _a2108, V _a2109, V _a2110, V[] _rest2106) => {
return Lit(ref _sh[341], _ln[341], ((V)(112D)), ((V)(54D)), Fn((V _arrowThis2120, int _argc2113, V P_2119, V _a2116, V _a2117, V _a2118, V[] _rest2114) => {
MC[] _mc2135 = _mc;
V o_2121 = default;
V ch_2122 = default;
V wd_2123 = default;
double X0_2124 = 0;
double G_2125 = 0;
o_2121 = Arr();
ch_2122 = CH_29;
wd_2123 = ((V)("#6b4226"));
X0_2124 = (-14D);
Invoke(o_2121, "push", Call(box_12, V.Undef, ((V)(X0_2124)), ((V)(0D)), ((V)(0D)), ((V)(66D)), ((V)(4D)), ((V)(46D)), ((V)("#2c2d31")), Lit(ref _sh[317], _ln[317], ((V)(3D)))), Call(box_12, V.Undef, ((V)(X0_2124)), ((V)(4D)), ((V)((-2D))), ((V)(64D)), ((V)(50D)), ((V)(42D)), ch_2122, Call(mt_35, V.Undef, Lit(ref _sh[318], _ln[318], ((V)(4D)), ((V)(2D))))), Call(box_12, V.Undef, ((V)(X0_2124)), ((V)(54D)), ((V)((-2D))), ((V)(66D)), ((V)(3D)), ((V)(44D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef, Lit(ref _sh[319], _ln[319], ((V)(3D))))), Call(slabX_17, V.Undef, ((V)(X0_2124)), ((V)(60D)), ((V)(17D)), ((V)(62D)), ((V)(1.6)), ((V)(1.6)), ch_2122, Call(mt_35, V.Undef)), Call(slabX_17, V.Undef, ((V)((X0_2124 + 32.4))), ((V)(10D)), ((V)((-2D))), ((V)(1.2)), ((V)(38D)), ((V)(36D)), wd_2123, Lit(ref _sh[320], _ln[320], ((V)(4D)), ((V)("wood")))));
InvokeC(Arr(((V)((-31D))), ((V)(31D))), "forEach", ref _mc2135[268], Fn((V _arrowThis2133, int _argc2126, V dx_2132, V _a2129, V _a2130, V _a2131, V[] _rest2127) => {
MC[] _mc2134 = _mc;
return PushC(o_2121, ref _mc2134[267], Call(cyl_14, V.Undef, Add(((V)(X0_2124)), dx_2132), ((V)(57D)), ((V)(17D)), ((V)(1D)), ((V)(4D)), ch_2122, Call(mt_35, V.Undef, Lit(ref _sh[321], _ln[321], ((V)(6D))))));
}, 1, "", true));
InvokeC(Arr(((V)((-16D))), ((V)(0D)), ((V)(16D))), "forEach", ref _mc2135[270], Fn((V _arrowThis2143, int _argc2136, V dx_2142, V _a2139, V _a2140, V _a2141, V[] _rest2137) => {
MC[] _mc2144 = _mc;
return PushC(o_2121, ref _mc2144[269], Call(cyl_14, V.Undef, Add(((V)(X0_2124)), dx_2142), ((V)(57D)), ((V)((-6D))), ((V)(4.5)), ((V)(6D)), WH_30, Lit(ref _sh[322], _ln[322], ((V)(12D)), ((V)("cer")))));
}, 1, "", true));
InvokeC(Arr(((V)((-14D))), ((V)(14D))), "forEach", ref _mc2135[271], Fn((V _arrowThis2152, int _argc2145, V dx_2151, V _a2148, V _a2149, V _a2150, V[] _rest2146) => {
V x_2153 = default;
x_2153 = Add(((V)(X0_2124)), dx_2151);
Invoke(o_2121, "push", Call(cyl_14, V.Undef, x_2153, ((V)(30D)), ((V)(22D)), ((V)(7D)), ((V)(7D)), ch_2122, Call(mt_35, V.Undef, Lit(ref _sh[323], _ln[323], ((V)(14D))))), Call(cyl_14, V.Undef, x_2153, ((V)(26D)), ((V)(22D)), ((V)(6D)), ((V)(4D)), ((V)("#3a3a3e")), Call(mt_35, V.Undef, Lit(ref _sh[324], _ln[324], ((V)(12D))))), Call(box_12, V.Undef, x_2153, ((V)(26D)), ((V)(33D)), ((V)(3.4)), ((V)(3.4)), ((V)(18D)), wd_2123, Lit(ref _sh[325], _ln[325], ((V)(1.6)), ((V)("wood")))), Call(cyl_14, V.Undef, x_2153, ((V)(21D)), ((V)(23D)), ((V)(1D)), ((V)(5D)), ch_2122, Call(mt_35, V.Undef, Lit(ref _sh[326], _ln[326], ((V)(6D))))), Call(cyl_14, V.Undef, x_2153, ((V)(8.4)), ((V)(24D)), ((V)(4.6)), ((V)(6.4)), WH_30, Lit(ref _sh[327], _ln[327], ((V)(14D)), ((V)("cer")))), Call(cyl_14, V.Undef, x_2153, ((V)(14.6)), ((V)(24D)), ((V)(4D)), ((V)(0.4)), ((V)("#a8693a")), Lit(ref _sh[328], _ln[328], ((V)(12D)), ((V)(1D)))), Call(box_12, V.Undef, Add(x_2153, ((V)(5D))), ((V)(10D)), ((V)(24D)), ((V)(2D)), ((V)(3.4)), ((V)(1.4)), WH_30, Lit(ref _sh[329], _ln[329], ((V)(0.8)))));
return default;
}, 1, "", true));
Invoke(o_2121, "push", Call(box_12, V.Undef, ((V)(X0_2124)), ((V)(4D)), ((V)(24D)), ((V)(60D)), ((V)(4D)), ((V)(12D)), ((V)("#3a3a3e")), Call(mt_35, V.Undef, Lit(ref _sh[330], _ln[330], ((V)(2D))))), Call(disc_19, V.Undef, ((V)(X0_2124)), ((V)(44D)), ((V)(19.4)), ((V)(6.4)), ((V)(1.2)), ch_2122, Call(mt_35, V.Undef)), Call(disc_19, V.Undef, ((V)(X0_2124)), ((V)(44D)), ((V)(20.6)), ((V)(5.2)), ((V)(0.4)), ((V)("#fffaf1"))), Call(cyl_14, V.Undef, ((V)((X0_2124 + 31D))), ((V)(18D)), ((V)(18D)), ((V)(1.2)), ((V)(26D)), ch_2122, Call(mt_35, V.Undef, Lit(ref _sh[331], _ln[331], ((V)(6D))))), Call(ball_15, V.Undef, ((V)((X0_2124 + 31D))), ((V)(44D)), ((V)(18D)), ((V)(2.6)), ((V)("#2c2d31")), Lit(ref _sh[332], _ln[332], ((V)(3D)), ((V)(8D)))), Call(disc_19, V.Undef, ((V)((X0_2124 - 24D))), ((V)(44D)), ((V)(19.4)), ((V)(2.6)), ((V)(1.4)), ((V)("#d9483b"))));
G_2125 = 40D;
InvokeSpread(o_2121, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(G_2125)), ((V)(0D)), ((V)(0D)), ((V)(22D)), ((V)(30D)), ((V)(26D)), ((V)("#2c2d31")), Call(mt_35, V.Undef, Lit(ref _sh[333], _ln[333], ((V)(4D)))))).Add(Call(cyl_14, V.Undef, ((V)(G_2125)), ((V)(30D)), ((V)(0D)), ((V)(9D)), ((V)(4D)), ((V)("#3a3a3e")), Lit(ref _sh[334], _ln[334], ((V)(14D))))).Add(Call(cyl_14, V.Undef, ((V)(G_2125)), ((V)(35D)), ((V)(0D)), ((V)(9D)), ((V)(15D)), ((V)("#5a3a20")), Lit(ref _sh[335], _ln[335], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(15D)), ((V)(0D)), ((V)(0.95))))))).Add(Call(cyl_14, V.Undef, ((V)(G_2125)), ((V)(34D)), ((V)(0D)), ((V)(10D)), ((V)(24D)), GL_31, Lit(ref _sh[336], _ln[336], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.55))), Arr(((V)(24D)), ((V)(0D)), ((V)(1.12)))), ((V)(0.45)), ((V)("cer"))))).Add(Call(cyl_14, V.Undef, ((V)(G_2125)), ((V)(58D)), ((V)(0D)), ((V)(11.4)), ((V)(2.4)), ((V)("#2c2d31")), Lit(ref _sh[337], _ln[337], ((V)(14D))))).Add(Call(cyl_14, V.Undef, ((V)(G_2125)), ((V)(6D)), ((V)(14D)), ((V)(4D)), ((V)(6D)), ch_2122, Call(mt_35, V.Undef, Lit(ref _sh[338], _ln[338], ((V)(10D)))))).Add(Call(disc_19, V.Undef, ((V)(G_2125)), ((V)(20D)), ((V)(13.2)), ((V)(3.4)), ((V)(1.4)), ch_2122, Call(mt_35, V.Undef))).Spread(InvokeC(Arr(Arr(((V)((-3D))), ((V)(2D))), Arr(((V)(2D)), ((V)((-2D)))), Arr(((V)(4D)), ((V)(3D)))), "map", ref _mc2135[272], Fn((V _arrowThis2165, int _argc2154, V _a2156, V _a2157, V _a2158, V _a2159, V[] _rest2155) => {
V x_2162 = default;
V z_2164 = default;
{ V _t2160 = ListOf(_a2156);
{ V _t2161 = GetIdx(_t2160, 0D);
x_2162 = _t2161; }
{ V _t2163 = GetIdx(_t2160, 1D);
z_2164 = _t2163; }
}
return Call(ball_15, V.Undef, Add(((V)(G_2125)), x_2162), ((V)(49.4)), z_2164, ((V)(1.6)), ((V)("#6b4226")), Lit(ref _sh[339], _ln[339], ((V)(0.7)), ((V)(3D)), ((V)(8D))));
}, 1, "", true))).V);
return o_2121;
return default;
}, 1, "build", true), Fn((V _arrowThis2173, int _argc2166, V c_2172, V _a2169, V _a2170, V _a2171, V[] _rest2167) => {
MC[] _mc2176 = _mc;
IC[] _ic2177 = _ic;
double X0_2174 = 0;
V g_2175 = default;
X0_2174 = (-14D);
g_2175 = InvokeC(c_2172, "p", ref _mc2176[273], ((V)(X0_2174)), ((V)(44D)), ((V)(21.2)));
return Lit(ref _sh[340], _ln[340], ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_2172, "p", ref _ic2177[179]), ((V)(21.2)), ((V)(44D)))).S("\"><g>").V(Call(at_38, V.Undef, ((V)("rotate")), ((V)("-50;30;10;40;-50")), ((V)(5D)))).S("<path d=\"M0 0L0 -4\" stroke=\"#d9483b\" stroke-width=\"0.8\" stroke-linecap=\"round\"/></g><circle r=\"0.8\" fill=\"#2c2d31\"/></g>").V(InvokeC(InvokeC(Arr(((V)((-14D))), ((V)(14D))), "map", ref _mc2176[274], Fn((V _arrowThis2186, int _argc2178, V dx_2184, V i_2185, V _a2182, V _a2183, V[] _rest2179) => {
return Add(Add(Call(drip_50, V.Undef, c_2172, Add(((V)(X0_2174)), dx_2184), ((V)(21D)), ((V)(15D)), ((V)(23D)), ((V)("#6b3a1a")), ((V)(0.5)), ((V)(((-ToNum(i_2185)) * 0.25)))), Call(drip_50, V.Undef, c_2172, Add(((V)(X0_2174)), dx_2184), ((V)(21D)), ((V)(15D)), ((V)(23D)), ((V)("#6b3a1a")), ((V)(0.5)), ((V)((((-ToNum(i_2185)) * 0.25) - 0.25))))), Call(steam_49, V.Undef, c_2172, Add(((V)(X0_2174)), dx_2184), ((V)(15D)), ((V)(24D)), ((V)(0.5)), ((V)(2D))));
}, 2, "", true)), "join", ref _mc2176[275], ((V)("")))).V(Call(steam_49, V.Undef, c_2172, ((V)((X0_2174 + 31D))), ((V)(18D)), ((V)(18D)), ((V)(0.6)), ((V)(2D)))).End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic245[180]);
SetC(N_24, "sommelier", Fn((V _arrowThis2194, int _argc2187, V S_2193, V _a2190, V _a2191, V _a2192, V[] _rest2188) => {
return Lit(ref _sh[353], _ln[353], ((V)(64D)), ((V)(48D)), Fn((V _arrowThis2201, int _argc2195, V _a2197, V _a2198, V _a2199, V _a2200, V[] _rest2196) => {
return Lit(ref _sh[342], _ln[342], ((V)(112D)), ((V)(46D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Arr(((V)(0D)), ((V)(20D)), ((V)(0D)), ((V)(0D))), Fn((V _arrowThis2209, int _argc2202, V P_2208, V _a2205, V _a2206, V _a2207, V[] _rest2203) => {
return Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(52D)), ((V)(4D)), ((V)(44D)), ((V)("#2a2c34")), Call(mt_35, V.Undef, Lit(ref _sh[343], _ln[343], ((V)(10D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(50D)), ((V)(94D)), ((V)(40D)), ((V)("#f1eee8")), Lit(ref _sh[344], _ln[344], ((V)(16D)), ((V)(3D)), ((V)("cer")))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(40D)), ((V)(20.4)), ((V)(40D)), ((V)(50D)), ((V)(1D)), ((V)("#121420")), Lit(ref _sh[345], _ln[345], ((V)(10D)))), Call(box_12, V.Undef, ((V)(0D)), ((V)(8D)), ((V)(14D)), ((V)(38D)), ((V)(26D)), ((V)(14D)), ((V)("#23252e")), Lit(ref _sh[346], _ln[346], ((V)(8D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(33D)), ((V)(14D)), ((V)(14D)), ((V)(1D)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[347], _ln[347], ((V)(16D)), ((V)(0.8))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(10D)), ((V)(15D)), ((V)(6.4)), ((V)(11D)), WH_30, Lit(ref _sh[348], _ln[348], ((V)(14D)), ((V)("cer")))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(19.6)), ((V)(15D)), ((V)(6.2)), ((V)("#f4e6d0")), Lit(ref _sh[349], _ln[349], ((V)(0.4)), ((V)(4D)), ((V)(14D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(98D)), ((V)(0D)), ((V)(20D)), ((V)(4D)), ((V)("#2a2c34")), Call(mt_35, V.Undef, Lit(ref _sh[350], _ln[350], ((V)(18D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(102D)), ((V)(0D)), ((V)(14D)), ((V)(1.6)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[351], _ln[351], ((V)(18D))))));
}, 1, "build", true), Fn((V _arrowThis2217, int _argc2210, V c_2216, V _a2213, V _a2214, V _a2215, V[] _rest2211) => {
MC[] _mc2231 = _mc;
IC[] _ic2265 = _ic;
V ui_2218 = default;
V ring_2219 = default;
V orbit_2220 = default;
V cup_2221 = default;
V u_2222 = default;
ui_2218 = ((V)(JsStrBuf.Begin().S("<rect x=\"-17\" y=\"2\" width=\"34\" height=\"0.8\" fill=\"#8fe8ff\" opacity=\"0.6\">").V(Call(an_37, V.Undef, ((V)("y")), ((V)("2;46;2")), ((V)(3D)))).S("</rect><text x=\"0\" y=\"8\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3.4\" fill=\"#8fe8ff\">AI SOMMELIER</text>").V(InvokeC(Call(rep_36, V.Undef, ((V)(9D)), Fn((V _arrowThis2230, int _argc2223, V i_2229, V _a2226, V _a2227, V _a2228, V[] _rest2224) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-15D) + (ToNum(i_2229) * 3.4))).S("\" y=\"16\" width=\"2.2\" height=\"12\" fill=\"").V(GetIdx(NE_27, (ToNum(i_2229) % 6D))).S("\">").V(Call(an_37, V.Undef, ((V)("height")), ((V)(JsStrBuf.Begin().N((4D + ((ToNum(i_2229) % 4D) * 2D))).S(";").N((12D - ((ToNum(i_2229) % 3D) * 2D))).S(";").N((4D + ((ToNum(i_2229) % 4D) * 2D))).End())), ((V)((0.8 + ((ToNum(i_2229) % 3D) * 0.2)))), ((V)(((-ToNum(i_2229)) * 0.1))))).S("</rect>").End()));
}, 1, "", true)), "join", ref _mc2231[276], ((V)("")))).S("<circle cx=\"0\" cy=\"38\" r=\"6\" fill=\"none\" stroke=\"#3a3c48\" stroke-width=\"1.6\"/><circle cx=\"0\" cy=\"38\" r=\"6\" fill=\"none\" stroke=\"#a6f06a\" stroke-width=\"1.6\" stroke-dasharray=\"38\" stroke-dashoffset=\"38\">").V(Call(an_37, V.Undef, ((V)("stroke-dashoffset")), ((V)("38;0;38")), ((V)(4D)))).S("</circle><text x=\"0\" y=\"39.4\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3\" fill=\"#fffaf1\">98%</text>").End()));
ring_2219 = Fn((V _arrowThis2242, int _argc2232, V y_2238, V rx_2239, V col_2240, V d_2241, V[] _rest2233) => {
IC[] _ic2243 = _ic;
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(planeH_45, V.Undef, GetC(c_2216, "p", ref _ic2243[181]), y_2238)).S("\"><ellipse rx=\"").V(rx_2239).S("\" ry=\"").V(rx_2239).S("\" fill=\"none\" stroke=\"").V(col_2240).S("\" stroke-width=\"1.4\" stroke-dasharray=\"6 4\" filter=\"url(#gw)\">").V(Call(an_37, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;40")), d_2241)).S("</ellipse></g>").End()));
}, 4, "", true);
orbit_2220 = InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis2251, int _argc2244, V i_2250, V _a2247, V _a2248, V _a2249, V[] _rest2245) => {
MC[] _mc2264 = _mc;
IC[] _ic2263 = _ic;
V pts_2252 = default;
pts_2252 = Call(rep_36, V.Undef, ((V)(25D)), Fn((V _arrowThis2260, int _argc2253, V j_2259, V _a2256, V _a2257, V _a2258, V[] _rest2254) => {
MC[] _mc2262 = _mc;
double a_2261 = 0;
a_2261 = (((ToNum(j_2259) / 24D) * 2D) * PI_32);
return Call(P2_39, V.Undef, InvokeC(c_2216, "p", ref _mc2262[277], ((V)((FdLibm.Cos(a_2261) * 17D))), ((V)(112D)), ((V)((FdLibm.Sin(a_2261) * 17D)))));
return default;
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_23, V.Undef, ((V)((2.2 * ToNum(GetC(c_2216, "k", ref _ic2263[182]))))))).S("\" fill=\"").V(GetK(Arr(((V)("#6b4226")), ((V)("#7f2030")), ((V)("#f2c94c"))), i_2250)).S("\"><animateMotion dur=\"5s\" begin=\"").N(((-ToNum(i_2250)) * 1.66)).S("s\" repeatCount=\"indefinite\" path=\"M").V(InvokeC(pts_2252, "join", ref _mc2264[278], ((V)("L")))).S("Z\"/></circle>").End()));
return default;
}, 1, "", true)), "join", ref _mc2231[279], ((V)("")));
cup_2221 = InvokeC(c_2216, "p", ref _mc2231[280], ((V)(0D)), ((V)(118D)), ((V)(0D)));
u_2222 = GetC(c_2216, "k", ref _ic2265[183]);
return Lit(ref _sh[352], _ln[352], GLOW_48, ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_2216, "p", ref _ic2265[184]), ((V)(21.2)), ((V)(90D)))).S("\">").V(ui_2218).S("</g>").V(Call(ring_2219, V.Undef, ((V)(106D)), ((V)(19D)), ((V)("#8fe8ff")), ((V)(3D)))).V(Call(ring_2219, V.Undef, ((V)(126D)), ((V)(13D)), ((V)("#b48cff")), ((V)(2.2)))).V(orbit_2220).S("<g>").V(Call(bob_47, V.Undef, ((V)(3D)), ((V)(2.4)))).S("<path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(cup_2221, 0)) - (7D * ToNum(u_2222))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(cup_2221, 1)) - (6D * ToNum(u_2222))))))).S("h").V(Call(f1_23, V.Undef, ((V)((14D * ToNum(u_2222)))))).S("l-2 ").V(Call(f1_23, V.Undef, ((V)((12D * ToNum(u_2222)))))).S("h").V(Call(f1_23, V.Undef, ((V)(((-10D) * ToNum(u_2222)))))).S("Z\" fill=\"#8fe8ff\" fill-opacity=\"0.18\" stroke=\"#8fe8ff\" stroke-width=\"0.9\" filter=\"url(#gw)\"/><path d=\"M").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(cup_2221, 0)) - (3D * ToNum(u_2222))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(cup_2221, 1)) - (9D * ToNum(u_2222))))))).S("q2 -3 0 -6t0 -6\" fill=\"none\" stroke=\"#c9f4ff\" stroke-width=\"0.8\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)(1.8)))).S("</path></g>").S("<g transform=\"").V(Call(planeH_45, V.Undef, GetC(c_2216, "p", ref _ic2265[185]), ((V)(22.2)))).S(" translate(0 15)\"><path d=\"M0 2.4C-3 0 -3 -2.4 -1.4 -2.6C-0.6 -2.7 0 -2 0 -1.4C0 -2 0.6 -2.7 1.4 -2.6C3 -2.4 3 0 0 2.4Z\" fill=\"#a8693a\"/></g>").End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic245[186]);
SetC(N_24, "synth", Fn((V _arrowThis2273, int _argc2266, V S_2272, V _a2269, V _a2270, V _a2271, V[] _rest2267) => {
return Lit(ref _sh[373], _ln[373], ((V)(92D)), ((V)(62D)), Fn((V _arrowThis2280, int _argc2274, V _a2276, V _a2277, V _a2278, V _a2279, V[] _rest2275) => {
return Lit(ref _sh[354], _ln[354], ((V)(60D)), ((V)(60D)), ((V)("url(#gNeon)")));
}, 0, "glow", true), Fn((V _arrowThis2288, int _argc2281, V P_2287, V _a2284, V _a2285, V _a2286, V[] _rest2282) => {
MC[] _mc2301 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(84D)), ((V)(28D)), ((V)(58D)), ((V)("#23252e")), Call(mt_35, V.Undef, Lit(ref _sh[355], _ln[355], ((V)(8D)), ((V)(2D)))))).Add(Call(slabX_17, V.Undef, ((V)(0D)), ((V)(22D)), ((V)(29.4)), ((V)(76D)), ((V)(2.4)), ((V)(0.8)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[356], _ln[356], ((V)(1D)))))).Add(Call(slab_16, V.Undef, ((V)((-24D))), ((V)(7D)), ((V)(29.6)), ((V)(26D)), ((V)(11D)), ((V)(0.6)), ((V)("#121420")), Lit(ref _sh[357], _ln[357], ((V)(2D))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(0D)), ((V)(76D)), ((V)(3D)), ((V)(52D)), ((V)("#3a3c48")), Call(mt_35, V.Undef, Lit(ref _sh[358], _ln[358], ((V)(4D)))))).Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(22D)), ((V)(1.6)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[359], _ln[359], ((V)(20D)), ((V)(0.7)))))).Spread(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-24D)))), Arr(((V)(36D)), ((V)((-24D)))), Arr(((V)((-36D))), ((V)(24D))), Arr(((V)(36D)), ((V)(24D)))), "map", ref _mc2301[281], Fn((V _arrowThis2300, int _argc2289, V _a2291, V _a2292, V _a2293, V _a2294, V[] _rest2290) => {
V x_2297 = default;
V z_2299 = default;
{ V _t2295 = ListOf(_a2291);
{ V _t2296 = GetIdx(_t2295, 0D);
x_2297 = _t2296; }
{ V _t2298 = GetIdx(_t2295, 1D);
z_2299 = _t2298; }
}
return Call(box_12, V.Undef, x_2297, ((V)(31D)), z_2299, ((V)(4D)), ((V)(54D)), ((V)(4D)), ((V)("#c9d0d6")), Call(mt_35, V.Undef, Lit(ref _sh[360], _ln[360], ((V)(1D)))));
}, 1, "", true))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(85D)), ((V)(0D)), ((V)(80D)), ((V)(5D)), ((V)(56D)), ((V)("#23252e")), Call(mt_35, V.Undef, Lit(ref _sh[361], _ln[361], ((V)(4D)))))).Add(Call(slabX_17, V.Undef, ((V)(0D)), ((V)(79D)), ((V)(0D)), ((V)(72D)), ((V)(2D)), ((V)(2D)), ((V)("#8a8f98")), Call(mt_35, V.Undef))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(31D)), ((V)(0D)), ((V)(72D)), ((V)(54D)), ((V)(50D)), GL_31, Lit(ref _sh[362], _ln[362], ((V)(2D)), ((V)(0.14)), ((V)("cer")), ((V)(1D))))).V;
}, 1, "build", true), Arr(Lit(ref _sh[368], _ln[368], Fn((V _arrowThis2308, int _argc2302, V _a2304, V _a2305, V _a2306, V _a2307, V[] _rest2303) => {
return Arr(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(32.6)), ((V)(0D)), ((V)(15D)), ((V)(8D)), ((V)("#e8b878")), Lit(ref _sh[363], _ln[363], ((V)(18D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(40.6)), ((V)(0D)), ((V)(15.4)), ((V)(3D)), ((V)("#fff6e8")), Lit(ref _sh[364], _ln[364], ((V)(18D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(43.6)), ((V)(0D)), ((V)(11D)), ((V)(6D)), ((V)("#c9874a")), Lit(ref _sh[365], _ln[365], ((V)(16D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(49.6)), ((V)(0D)), ((V)(11.4)), ((V)(2.4)), ((V)("#fff6e8")), Lit(ref _sh[366], _ln[366], ((V)(16D)))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(3.4)), ((V)("#d9483b")), Lit(ref _sh[367], _ln[367], ((V)(4D)))));
}, 0, "build", true), Fn((V _arrowThis2317, int _argc2309, V p_2315, V s_2316, V _a2313, V _a2314, V[] _rest2310) => {
return Call(about_40, V.Undef, Call(p_2315, V.Undef, ((V)(0D)), ((V)(32.6)), ((V)(0D))), Call(at_38, V.Undef, ((V)("scale")), ((V)("1 0.05;1 1;1 1;1 0.05")), ((V)(7D)), ((V)(0D)), ((V)("0;0.55;0.92;1"))), s_2316);
}, 2, "wrap", true)), Lit(ref _sh[371], _ln[371], FnTup((V _arrowThis2324, int _argc2318, V _a2320, V _a2321, V _a2322, V _a2323, V[] _rest2319) => {
return new Tup(Call(box_12, V.Undef, ((V)(0D)), ((V)(74D)), ((V)(0D)), ((V)(12D)), ((V)(9D)), ((V)(12D)), ((V)("#c9d0d6")), Call(mt_35, V.Undef, Lit(ref _sh[369], _ln[369], ((V)(2D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(68D)), ((V)(0D)), ((V)(2D)), ((V)(6D)), ((V)("#3a3c48")), Call(mt_35, V.Undef, Lit(ref _sh[370], _ln[370], ((V)(8D))))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(66D)), ((V)(0D)), ((V)(1.6)), ((V)("#8fe8ff")), Call(em_26, V.Undef)));
}, 0, "build", true), Fn((V _arrowThis2333, int _argc2325, V p_2331, V s_2332, V _a2329, V _a2330, V[] _rest2326) => {
Tup v_2334 = default;
Tup o_2335 = default;
V dx_2336 = default;
V dy_2337 = default;
v_2334 = CallT(p_2331, V.Undef, ((V)(26D)), ((V)(0D)), ((V)(0D)));
o_2335 = CallT(p_2331, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_2336 = Call(f1_23, V.Undef, ((V)((ToNum(v_2334.Get(0)) - ToNum(o_2335.Get(0))))));
dy_2337 = Call(f1_23, V.Undef, ((V)((ToNum(v_2334.Get(1)) - ToNum(o_2335.Get(1))))));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_38, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("-").V(dx_2336).S(" -").V(dy_2337).S(";").V(dx_2336).S(" ").V(dy_2337).S(";-").V(dx_2336).S(" -").V(dy_2337).End())), ((V)(1.75)))).V(s_2332).S("</g>").End()));
return default;
}, 2, "wrap", true))), Fn((V _arrowThis2345, int _argc2338, V c_2344, V _a2341, V _a2342, V _a2343, V[] _rest2339) => {
MC[] _mc2350 = _mc;
IC[] _ic2351 = _ic;
V a_2346 = default;
V b_2347 = default;
V u_2348 = default;
double h_2349 = 0;
a_2346 = InvokeC(c_2344, "p", ref _mc2350[282], ((V)((-36D))), ((V)(31D)), ((V)(26D)));
b_2347 = InvokeC(c_2344, "p", ref _mc2350[283], ((V)(36D)), ((V)(31D)), ((V)(26D)));
u_2348 = GetC(c_2344, "k", ref _ic2351[187]);
h_2349 = ((54D * ToNum(u_2348)) * ToNum(GetC(X_9, "CA", ref _ic2351[188])));
return Lit(ref _sh[372], _ln[372], GLOW_48, ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_23, V.Undef, GetI(a_2346, 0))).S("\" y=\"").V(Call(f1_23, V.Undef, GetI(a_2346, 1))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(b_2347, 0)) - ToNum(GetI(a_2346, 0))))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((1.2 * ToNum(u_2348)))))).S("\" fill=\"#8fe8ff\" opacity=\"0.8\" filter=\"url(#gw)\">").V(Call(an_37, V.Undef, ((V)("y")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(a_2346, 1))).S(";").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(a_2346, 1)) - h_2349))))).S(";").V(Call(f1_23, V.Undef, GetI(a_2346, 1))).End())), ((V)(3.5)))).S("</rect>").V(InvokeC(Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis2359, int _argc2352, V i_2358, V _a2355, V _a2356, V _a2357, V[] _rest2353) => {
return Call(spark_51, V.Undef, c_2344, ((V)(((-26D) + (ToNum(i_2358) * 10D)))), ((V)((40D + ((ToNum(i_2358) % 3D) * 10D)))), ((V)(10D)), ((V)(0.6)), ((V)(((-ToNum(i_2358)) * 0.3))), ((V)("#c9f4ff")));
}, 1, "", true)), "join", ref _mc2350[284], ((V)("")))).S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_2344, "p", ref _ic2351[189]), ((V)(29.8)), ((V)(18D)))).S("\"><text x=\"-24\" y=\"0\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3.4\" fill=\"#8fe8ff\">PRINTING").S("</text><rect x=\"-34\" y=\"2.4\" width=\"20\" height=\"1.2\" fill=\"#3a3c48\"/><rect x=\"-34\" y=\"2.4\" width=\"20\" height=\"1.2\" fill=\"#a6f06a\">").V(Call(an_37, V.Undef, ((V)("width")), ((V)("0;20;20;0")), ((V)(7D)), ((V)(0D)), ((V)("0;0.55;0.92;1")))).S("</rect></g>").End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic245[190]);
SetC(N_24, "fruitJar", Fn((V _arrowThis2367, int _argc2360, V S_2366, V _a2363, V _a2364, V _a2365, V[] _rest2361) => {
return Lit(ref _sh[398], _ln[398], ((V)(96D)), ((V)(46D)), Fn((V _arrowThis2375, int _argc2368, V P_2374, V _a2371, V _a2372, V _a2373, V[] _rest2369) => {
MC[] _mc2382 = _mc;
V o_2376 = default;
V wire_2377 = default;
double bx_2378 = 0;
V apple_2379 = default;
V orange_2380 = default;
double jx_2381 = 0;
o_2376 = Arr();
wire_2377 = ((V)("#3a3a3e"));
bx_2378 = (-20D);
InvokeC(o_2376, "push", ref _mc2382[285], Call(cyl_14, V.Undef, ((V)(bx_2378)), ((V)(0D)), ((V)(0D)), ((V)(12D)), ((V)(2D)), wire_2377, Call(mt_35, V.Undef, Lit(ref _sh[374], _ln[374], ((V)(16D))))), Call(arcW_18, V.Undef, ((V)(bx_2378)), ((V)(2D)), ((V)(0D)), ((V)(20D)), ((V)(18D)), ((V)(1.2)), ((V)(1.2)), ((V)(0D)), ((V)((2D * PI_32))), wire_2377, Call(mt_35, V.Undef, Lit(ref _sh[375], _ln[375], ((V)(18D))))), Call(arcW_18, V.Undef, ((V)(bx_2378)), ((V)(13D)), ((V)(0D)), ((V)(24D)), ((V)(21D)), ((V)(1.4)), ((V)(1.4)), ((V)(0D)), ((V)((2D * PI_32))), wire_2377, Call(mt_35, V.Undef, Lit(ref _sh[376], _ln[376], ((V)(18D))))));
Call(rep_36, V.Undef, ((V)(8D)), Fn((V _arrowThis2390, int _argc2383, V i_2389, V _a2386, V _a2387, V _a2388, V[] _rest2384) => {
MC[] _mc2392 = _mc;
double a_2391 = 0;
a_2391 = (((ToNum(i_2389) / 8D) * 2D) * PI_32);
PushC(o_2376, ref _mc2392[286], Call(cyl_14, V.Undef, ((V)((bx_2378 + (FdLibm.Cos(a_2391) * 21D)))), ((V)(2D)), ((V)((FdLibm.Sin(a_2391) * 19D))), ((V)(0.8)), ((V)(11D)), wire_2377, Call(mt_35, V.Undef, Lit(ref _sh[377], _ln[377], ((V)(4D))))));
return default;
}, 1, "", true));
apple_2379 = FnTup((V _arrowThis2403, int _argc2393, V x_2399, V y_2400, V z_2401, V col_2402, V[] _rest2394) => {
return new Tup(Call(ball_15, V.Undef, x_2399, y_2400, z_2401, ((V)(6.4)), col_2402, Lit(ref _sh[378], _ln[378], ((V)(0.92)), ((V)(6D)), ((V)(14D)))), Call(cyl_14, V.Undef, x_2399, Add(y_2400, ((V)(11.4))), z_2401, ((V)(0.6)), ((V)(3D)), ((V)("#5a3a20")), Lit(ref _sh[379], _ln[379], ((V)(4D)))), Call(ball_15, V.Undef, Add(x_2399, ((V)(2D))), Add(y_2400, ((V)(12.6))), z_2401, ((V)(2.2)), ((V)("#5fa84a")), Lit(ref _sh[380], _ln[380], ((V)(1.4)), ((V)(0.4)), ((V)(3D)), ((V)(8D)))));
}, 4, "", true);
orange_2380 = FnTup((V _arrowThis2413, int _argc2404, V x_2410, V y_2411, V z_2412, V _a2409, V[] _rest2405) => {
return new Tup(Call(ball_15, V.Undef, x_2410, y_2411, z_2412, ((V)(6.6)), ((V)("#f2932c")), Lit(ref _sh[381], _ln[381], ((V)(6D)), ((V)(14D)))), Call(ball_15, V.Undef, x_2410, Add(y_2411, ((V)(12.6))), Add(z_2412, ((V)(1D))), ((V)(1D)), ((V)("#6a8a3a")), Lit(ref _sh[382], _ln[382], ((V)(3D)), ((V)(6D)))));
}, 3, "", true);
InvokeSpread(o_2376, "push", new ArrBuilder().Spread(Call(orange_2380, V.Undef, ((V)((bx_2378 - 6D))), ((V)(4D)), ((V)((-6D))))).Spread(Call(apple_2379, V.Undef, ((V)((bx_2378 + 2D))), ((V)(4D)), ((V)((-8D))), ((V)("#9fcf4a")))).Spread(Call(apple_2379, V.Undef, ((V)((bx_2378 - 9D))), ((V)(4D)), ((V)(4D)), ((V)("#d9363b")))).Spread(Call(orange_2380, V.Undef, ((V)((bx_2378 + 7D))), ((V)(4D)), ((V)(6D)))).Spread(Call(apple_2379, V.Undef, ((V)((bx_2378 + 1D))), ((V)(13D)), ((V)(0D)), ((V)("#c42a30")))).V);
InvokeC(o_2376, "push", ref _mc2382[287], Call(arcW_18, V.Undef, ((V)((bx_2378 + 3D))), ((V)(17D)), ((V)(4D)), ((V)(12D)), ((V)(12D)), ((V)(3.4)), ((V)(3.8)), ((V)((PI_32 * 1.12))), ((V)((PI_32 * 1.88))), ((V)("#f6d24a")), Lit(ref _sh[383], _ln[383], ((V)(8D)))), Call(arcW_18, V.Undef, ((V)((bx_2378 + 3D))), ((V)(20D)), ((V)(2D)), ((V)(12D)), ((V)(12D)), ((V)(3.4)), ((V)(3.8)), ((V)((PI_32 * 1.12))), ((V)((PI_32 * 1.88))), ((V)("#f2c94c")), Lit(ref _sh[384], _ln[384], ((V)(8D)))), Call(cyl_14, V.Undef, ((V)(((bx_2378 + 3D) + (FdLibm.Cos((PI_32 * 1.12)) * 10D)))), ((V)(18D)), ((V)((4D + (FdLibm.Sin((PI_32 * 1.12)) * 10D)))), ((V)(1.2)), ((V)(5D)), ((V)("#6b4a20")), Lit(ref _sh[385], _ln[385], ((V)(6D)))));
Call(rep_36, V.Undef, ((V)(10D)), Fn((V _arrowThis2421, int _argc2414, V i_2420, V _a2417, V _a2418, V _a2419, V[] _rest2415) => {
MC[] _mc2422 = _mc;
return PushC(o_2376, ref _mc2422[288], Call(ball_15, V.Undef, ((V)((((bx_2378 + 14D) + ((ToNum(i_2420) % 3D) * 3D)) - 3D))), ((V)(((12D + (System.Math.Floor((ToNum(i_2420) / 3D)) * 3.2)) - (GtN(i_2420, 8D) ? 1D : 0D)))), ((V)(((-2D) + ((ToNum(i_2420) % 2D) * 2.6)))), ((V)(2.3)), ((V)((NumTruthy((ToNum(i_2420) % 2D)) ? "#6b3a8a" : "#7d4a9a"))), Lit(ref _sh[386], _ln[386], ((V)(3D)), ((V)(8D)))));
}, 1, "", true));
InvokeC(o_2376, "push", ref _mc2382[289], Call(ball_15, V.Undef, ((V)((bx_2378 - 15D))), ((V)(10D)), ((V)(4D)), ((V)(5D)), ((V)("#c9d84a")), Lit(ref _sh[387], _ln[387], ((V)(5D)), ((V)(12D)))), Call(ball_15, V.Undef, ((V)((bx_2378 - 15D))), ((V)(18D)), ((V)(4D)), ((V)(3.4)), ((V)("#c9d84a")), Lit(ref _sh[388], _ln[388], ((V)(4D)), ((V)(10D)))), Call(cyl_14, V.Undef, ((V)((bx_2378 - 15D))), ((V)(24.4)), ((V)(4D)), ((V)(0.5)), ((V)(3D)), ((V)("#5a3a20")), Lit(ref _sh[389], _ln[389], ((V)(4D)))));
jx_2381 = 28D;
PushC(o_2376, ref _mc2382[290], Call(cyl_14, V.Undef, ((V)(jx_2381)), ((V)(0D)), ((V)(0D)), ((V)(13D)), ((V)(2D)), ((V)("#e9e3d6")), Lit(ref _sh[390], _ln[390], ((V)(18D)), ((V)("cer")))));
Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis2430, int _argc2423, V i_2429, V _a2426, V _a2427, V _a2428, V[] _rest2424) => {
MC[] _mc2441 = _mc;
double y_2431 = 0;
double x_2432 = 0;
y_2431 = (2D + (ToNum(i_2429) * 4.2));
x_2432 = (jx_2381 + (NumTruthy((ToNum(i_2429) % 2D)) ? 1.5 : (-1.5)));
InvokeSpread(o_2376, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(x_2432)), ((V)(y_2431)), ((V)(((ToNum(i_2429) % 3D) - 1D))), ((V)(9.6)), ((V)(3.4)), ((V)((((ToNum(i_2429) % 3D) == 2D) ? "#7a4a28" : "#d8a060"))), Lit(ref _sh[391], _ln[391], ((V)(16D)), ((V)("paint")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(1.7)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.4)), ((V)(0D)), ((V)(0.94))))))).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2441[291], Fn((V _arrowThis2440, int _argc2433, V j_2439, V _a2436, V _a2437, V _a2438, V[] _rest2434) => {
return Call(ball_15, V.Undef, ((V)((x_2432 + (FdLibm.Cos(((ToNum(i_2429) * 2D) + (ToNum(j_2439) * 2.1))) * 5D)))), ((V)((y_2431 + 2.9))), ((V)((((ToNum(i_2429) % 3D) - 1D) + (FdLibm.Sin(((ToNum(i_2429) * 2D) + (ToNum(j_2439) * 2.1))) * 5D)))), ((V)(1.1)), ((V)((((ToNum(i_2429) % 3D) == 2D) ? "#f4e2b8" : "#3a2010"))), Lit(ref _sh[392], _ln[392], ((V)(0.6)), ((V)(3D)), ((V)(6D))));
}, 1, "", true))).V);
return default;
}, 1, "", true));
InvokeSpread(o_2376, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(jx_2381)), ((V)(2D)), ((V)(0D)), ((V)(12.6)), ((V)(30D)), GL_31, Lit(ref _sh[393], _ln[393], ((V)(18D)), ((V)(0.16)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.96))), Arr(((V)(26D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.8))))))).Add(Call(cyl_14, V.Undef, ((V)(jx_2381)), ((V)(32D)), ((V)(0D)), ((V)(10.6)), ((V)(4D)), ((V)("#efe7d8")), Lit(ref _sh[394], _ln[394], ((V)(18D)), ((V)("cer"))))).Add(Call(ball_15, V.Undef, ((V)(jx_2381)), ((V)(36D)), ((V)(0D)), ((V)(3.4)), ((V)("#efe7d8")), Lit(ref _sh[395], _ln[395], ((V)(4D))))).Add(Call(cyl_14, V.Undef, ((V)((jx_2381 + 6D))), ((V)(0D)), ((V)(16D)), ((V)(8D)), ((V)(3D)), ((V)("#d8a060")), Lit(ref _sh[396], _ln[396], ((V)(16D))))).Spread(InvokeC(Arr(Arr(((V)(3D)), ((V)(14D))), Arr(((V)(8D)), ((V)(18D))), Arr(((V)(9D)), ((V)(13D)))), "map", ref _mc2382[292], Fn((V _arrowThis2453, int _argc2442, V _a2444, V _a2445, V _a2446, V _a2447, V[] _rest2443) => {
V x_2450 = default;
V z_2452 = default;
{ V _t2448 = ListOf(_a2444);
{ V _t2449 = GetIdx(_t2448, 0D);
x_2450 = _t2449; }
{ V _t2451 = GetIdx(_t2448, 1D);
z_2452 = _t2451; }
}
return Call(ball_15, V.Undef, Add(((V)(jx_2381)), x_2450), ((V)(2.6)), z_2452, ((V)(1.1)), ((V)("#3a2010")), Lit(ref _sh[397], _ln[397], ((V)(0.6)), ((V)(3D)), ((V)(6D))));
}, 1, "", true))).V);
return o_2376;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic245[191]);
SetC(N_24, "cookieJar", Fn((V _arrowThis2461, int _argc2454, V S_2460, V _a2457, V _a2458, V _a2459, V[] _rest2455) => {
return Lit(ref _sh[409], _ln[409], ((V)(74D)), ((V)(52D)), Fn((V _arrowThis2469, int _argc2462, V P_2468, V _a2465, V _a2466, V _a2467, V[] _rest2463) => {
MC[] _mc2503 = _mc;
V o_2470 = default;
o_2470 = Arr(Call(box_12, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(68D)), ((V)(1.2)), ((V)(48D)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[399], _ln[399], ((V)(6D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(1.2)), ((V)(0D)), ((V)(66D)), ((V)(3.2)), ((V)(46D)), ((V)("#efebe5")), Lit(ref _sh[400], _ln[400], ((V)(6D)), ((V)("cer")))));
Call(rep_36, V.Undef, ((V)(8D)), Fn((V _arrowThis2478, int _argc2471, V i_2477, V _a2474, V _a2475, V _a2476, V[] _rest2472) => {
MC[] _mc2490 = _mc;
double y_2479 = 0;
double x_2480 = 0;
V ck_2481 = default;
y_2479 = (4.4 + (ToNum(i_2477) * 3.8));
x_2480 = (NumTruthy((ToNum(i_2477) % 2D)) ? 1.6 : (-1.6));
ck_2481 = ((V)((((ToNum(i_2477) % 4D) == 3D) ? "#7a4a28" : "#d8a060")));
InvokeSpread(o_2470, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(x_2480)), ((V)(y_2479)), ((V)(((ToNum(i_2477) % 3D) - 1D))), ((V)(12D)), ((V)(3.2)), ck_2481, Lit(ref _sh[401], _ln[401], ((V)(18D)), ((V)("paint")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.94))), Arr(((V)(1.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(3.2)), ((V)(0D)), ((V)(0.94))))))).Spread(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc2490[293], Fn((V _arrowThis2489, int _argc2482, V j_2488, V _a2485, V _a2486, V _a2487, V[] _rest2483) => {
return Call(ball_15, V.Undef, ((V)((x_2480 + (FdLibm.Cos(((ToNum(i_2477) * 1.7) + (ToNum(j_2488) * 1.6))) * 6.4)))), ((V)((y_2479 + 2.7))), ((V)((((ToNum(i_2477) % 3D) - 1D) + (FdLibm.Sin(((ToNum(i_2477) * 1.7) + (ToNum(j_2488) * 1.6))) * 6.4)))), ((V)(1.3)), ((V)((SEqS(ck_2481, "#7a4a28") ? "#f4e2b8" : "#3a2010"))), Lit(ref _sh[402], _ln[402], ((V)(0.6)), ((V)(3D)), ((V)(6D))));
}, 1, "", true))).V);
return default;
}, 1, "", true));
InvokeSpread(o_2470, "push", new ArrBuilder().Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(4.4)), ((V)(0D)), ((V)(22D)), ((V)(40D)), GL_31, Lit(ref _sh[403], _ln[403], ((V)(22D)), ((V)(0.16)), ((V)("cer")), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(18D)), ((V)(0D)), ((V)(1D))), Arr(((V)(30D)), ((V)(0D)), ((V)(0.82))), Arr(((V)(36D)), ((V)(0D)), ((V)(0.5))), Arr(((V)(40D)), ((V)(0D)), ((V)(0.12))))))).Add(Call(ball_15, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(3.6)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[404], _ln[404], ((V)(4D)))))).Add(Call(cyl_14, V.Undef, ((V)(22D)), ((V)(4.4)), ((V)(16D)), ((V)(8.6)), ((V)(3D)), ((V)("#d8a060")), Lit(ref _sh[405], _ln[405], ((V)(16D))))).Spread(InvokeC(Arr(Arr(((V)(19D)), ((V)(14D))), Arr(((V)(24D)), ((V)(19D))), Arr(((V)(25D)), ((V)(13D)))), "map", ref _mc2503[294], Fn((V _arrowThis2502, int _argc2491, V _a2493, V _a2494, V _a2495, V _a2496, V[] _rest2492) => {
V x_2499 = default;
V z_2501 = default;
{ V _t2497 = ListOf(_a2493);
{ V _t2498 = GetIdx(_t2497, 0D);
x_2499 = _t2498; }
{ V _t2500 = GetIdx(_t2497, 1D);
z_2501 = _t2500; }
}
return Call(ball_15, V.Undef, x_2499, ((V)(7D)), z_2501, ((V)(1.2)), ((V)("#3a2010")), Lit(ref _sh[406], _ln[406], ((V)(0.6)), ((V)(3D)), ((V)(6D))));
}, 1, "", true))).Add(Call(cyl_14, V.Undef, ((V)((-22D))), ((V)(4.4)), ((V)(16D)), ((V)(8.6)), ((V)(3D)), ((V)("#7a4a28")), Lit(ref _sh[407], _ln[407], ((V)(16D))))).Spread(InvokeC(Arr(Arr(((V)((-24D))), ((V)(14D))), Arr(((V)((-19D))), ((V)(18D)))), "map", ref _mc2503[295], Fn((V _arrowThis2515, int _argc2504, V _a2506, V _a2507, V _a2508, V _a2509, V[] _rest2505) => {
V x_2512 = default;
V z_2514 = default;
{ V _t2510 = ListOf(_a2506);
{ V _t2511 = GetIdx(_t2510, 0D);
x_2512 = _t2511; }
{ V _t2513 = GetIdx(_t2510, 1D);
z_2514 = _t2513; }
}
return Call(ball_15, V.Undef, x_2512, ((V)(7D)), z_2514, ((V)(1.2)), ((V)("#f4e2b8")), Lit(ref _sh[408], _ln[408], ((V)(0.6)), ((V)(3D)), ((V)(6D))));
}, 1, "", true))).V);
return o_2470;
return default;
}, 1, "build", true));
}, 1, "", true), ref _ic245[192]);
SetC(N_24, "luxCounter", Fn((V _arrowThis2523, int _argc2516, V S_2522, V _a2519, V _a2520, V _a2521, V[] _rest2517) => {
MC[] _mc2540 = _mc;
IC[] _ic2539 = _ic;
V nm_2524 = default;
V obs_2525 = default;
V shp_2526 = default;
V top_2527 = default;
V vein_2528 = default;
V cab_2529 = default;
V hw_2530 = default;
double TH_2531 = 0;
V SEG_2532 = default;
V xs_2533 = default;
V zs_2534 = default;
double W_2535 = 0;
double D_2536 = 0;
V R_2537 = default;
V lift_2538 = default;
nm_2524 = GetC(S_2522, "nm", ref _ic2539[193]);
obs_2525 = InvokeC(NewRegExp(RX28, "obsidian", ""), "test", ref _mc2540[296], nm_2524);
shp_2526 = (GetC(S_2522, "shape", ref _ic2539[194]) is var _t2541 && Truthy(_t2541) ? _t2541 : ((V)("L")));
top_2527 = ((V)((Truthy(obs_2525) ? "#25222a" : "#f4f1ec")));
vein_2528 = (Truthy(obs_2525) ? GOLD_28 : ((V)("#c9c1b5")));
cab_2529 = ((V)((Truthy(obs_2525) ? "#2e3138" : (Truthy(InvokeC(NewRegExp(RX29, "navy", ""), "test", ref _mc2540[297], nm_2524)) ? "#22324a" : "#1f4f3e"))));
hw_2530 = GOLD_28;
TH_2531 = 59.2;
SEG_2532 = (SEqS(shp_2526, "U") ? Arr(Arr(((V)((-112D))), ((V)(112D)), ((V)((-68D))), ((V)((-16D)))), Arr(((V)((-164D))), ((V)((-112D))), ((V)((-68D))), ((V)(78D))), Arr(((V)(112D)), ((V)(164D)), ((V)((-68D))), ((V)(78D)))) : (SEqS(shp_2526, "L") ? Arr(Arr(((V)((-70D))), ((V)(120D)), ((V)((-68D))), ((V)((-16D)))), Arr(((V)((-122D))), ((V)((-70D))), ((V)((-68D))), ((V)(86D)))) : Arr(Arr(((V)((-92D))), ((V)(92D)), ((V)((-38D))), ((V)(38D))))));
xs_2533 = InvokeC(SEG_2532, "flatMap", ref _mc2540[298], FnTup((V _arrowThis2549, int _argc2542, V s_2548, V _a2545, V _a2546, V _a2547, V[] _rest2543) => {
return new Tup(GetI(s_2548, 0), GetI(s_2548, 1));
}, 1, "", true));
zs_2534 = InvokeC(SEG_2532, "flatMap", ref _mc2540[299], FnTup((V _arrowThis2557, int _argc2550, V s_2556, V _a2553, V _a2554, V _a2555, V[] _rest2551) => {
return new Tup(GetI(s_2556, 2), GetI(s_2556, 3));
}, 1, "", true));
W_2535 = (ToNum(InvokeSpread(GV("Math", ref _ic2539[195]), "max", new ArrBuilder().Spread(xs_2533).V)) - ToNum(InvokeSpread(GV("Math", ref _ic2539[196]), "min", new ArrBuilder().Spread(xs_2533).V)));
D_2536 = (ToNum(InvokeSpread(GV("Math", ref _ic2539[197]), "max", new ArrBuilder().Spread(zs_2534).V)) - ToNum(InvokeSpread(GV("Math", ref _ic2539[198]), "min", new ArrBuilder().Spread(zs_2534).V)));
R_2537 = Call(rng_55, V.Undef, nm_2524);
lift_2538 = (Truthy(GetC(S_2522, "lift", ref _ic2539[199])) ? Arr(Lit(ref _sh[414], _ln[414], Fn((V _arrowThis2564, int _argc2558, V _a2560, V _a2561, V _a2562, V _a2563, V[] _rest2559) => {
MC[] _mc2575 = _mc;
V o_2565 = default;
o_2565 = Arr(Call(box_12, V.Undef, ((V)((-10D))), ((V)(TH_2531)), ((V)((-60D))), ((V)(120D)), ((V)(46D)), ((V)(14D)), cab_2529, Lit(ref _sh[410], _ln[410], ((V)(2D)), ((V)((Truthy(obs_2525) ? "paint" : "wood"))))), Call(box_12, V.Undef, ((V)((-10D))), ((V)((TH_2531 + 46D))), ((V)((-60D))), ((V)(124D)), ((V)(3D)), ((V)(16D)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[411], _ln[411], ((V)(1D))))));
InvokeC(Arr(((V)((-50D))), ((V)((-10D))), ((V)(30D))), "forEach", ref _mc2575[301], Fn((V _arrowThis2573, int _argc2566, V x_2572, V _a2569, V _a2570, V _a2571, V[] _rest2567) => {
MC[] _mc2574 = _mc;
return InvokeC(o_2565, "push", ref _mc2574[300], Call(slab_16, V.Undef, x_2572, ((V)((TH_2531 + 4D))), ((V)((-52.6))), ((V)(36D)), ((V)(38D)), ((V)(0.8)), ((V)("#cfe8f2")), Lit(ref _sh[412], _ln[412], ((V)(2D)), ((V)(0.6)))), Call(box_12, V.Undef, Add(x_2572, ((V)(15D))), ((V)((TH_2531 + 14D))), ((V)((-51.6))), ((V)(1.6)), ((V)(12D)), ((V)(1.6)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[413], _ln[413], ((V)(0.8))))));
}, 1, "", true));
return o_2565;
return default;
}, 0, "build", true), Fn((V _arrowThis2584, int _argc2576, V p_2582, V s_2583, V _a2580, V _a2581, V[] _rest2577) => {
return Call(about_40, V.Undef, Call(p_2582, V.Undef, ((V)((-10D))), ((V)(TH_2531)), ((V)((-60D)))), Call(at_38, V.Undef, ((V)("scale")), ((V)("1 0.04;1 1;1 1;1 0.04")), ((V)(8D)), ((V)(0D)), ((V)("0;0.25;0.75;1"))), s_2583);
}, 2, "wrap", true), ((V)(1D)))) : V.Null);
return Lit(ref _sh[445], _ln[445], ((V)(W_2535)), ((V)(D_2536)), ((V)(TH_2531)), ((V)((SEqS(shp_2526, "I") ? 0D : (-42D)))), ((V)((SEqS(shp_2526, "I") ? 120D : 110D))), lift_2538, Fn((V _arrowThis2592, int _argc2585, V P_2591, V _a2588, V _a2589, V _a2590, V[] _rest2586) => {
MC[] _mc2695 = _mc;
IC[] _ic2696 = _ic;
V o_2593 = default;
o_2593 = Arr();
InvokeC(SEG_2532, "forEach", ref _mc2695[316], Fn((V _arrowThis2610, int _argc2594, V _a2596, V si_2600, V _a2598, V _a2599, V[] _rest2595) => {
MC[] _mc2617 = _mc;
double cx_2611 = 0;
double cz_2612 = 0;
double w_2613 = 0;
double d_2614 = 0;
V leg_2615 = default;
V door_2616 = default;
V x0_2603 = default;
V x1_2605 = default;
V z0_2607 = default;
V z1_2609 = default;
{ V _t2601 = ListOf(_a2596);
{ V _t2602 = GetIdx(_t2601, 0D);
x0_2603 = _t2602; }
{ V _t2604 = GetIdx(_t2601, 1D);
x1_2605 = _t2604; }
{ V _t2606 = GetIdx(_t2601, 2D);
z0_2607 = _t2606; }
{ V _t2608 = GetIdx(_t2601, 3D);
z1_2609 = _t2608; }
}
cx_2611 = (ToNum(Add(x0_2603, x1_2605)) / 2D);
cz_2612 = (ToNum(Add(z0_2607, z1_2609)) / 2D);
w_2613 = (ToNum(x1_2605) - ToNum(x0_2603));
d_2614 = (ToNum(z1_2609) - ToNum(z0_2607));
leg_2615 = ((d_2614 > 80D) ? V.True : V.False);
InvokeC(o_2593, "push", ref _mc2617[302], Call(box_12, V.Undef, ((V)(cx_2611)), ((V)(0D)), ((V)(cz_2612)), ((V)((w_2613 - 6D))), ((V)(6D)), ((V)((d_2614 - 6D))), ((V)("#1d1d20")), Lit(ref _sh[415], _ln[415], ((V)(1D)))), Call(box_12, V.Undef, ((V)(cx_2611)), ((V)(6D)), ((V)(cz_2612)), ((V)(w_2613)), ((V)(47.4)), ((V)(d_2614)), cab_2529, Lit(ref _sh[416], _ln[416], ((V)(2D)), ((V)((Truthy(obs_2525) ? "paint" : "wood"))))), Call(box_12, V.Undef, ((V)(cx_2611)), ((V)(53.4)), ((V)(cz_2612)), ((V)((w_2613 + 5D))), ((V)(1.4)), ((V)((d_2614 + 5D))), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[417], _ln[417], ((V)(2D))))), Call(box_12, V.Undef, ((V)(cx_2611)), ((V)(54.8)), ((V)(cz_2612)), ((V)((w_2613 + 4D))), ((V)(4.4)), ((V)((d_2614 + 4D))), top_2527, Lit(ref _sh[418], _ln[418], ((V)(2D)), ((V)("cer")))));
Call(rep_36, V.Undef, ((V)(5D)), Fn((V _arrowThis2624, int _argc2618, V _a2620, V _a2621, V _a2622, V _a2623, V[] _rest2619) => {
MC[] _mc2625 = _mc;
return PushC(o_2593, ref _mc2625[303], Call(box_12, V.Undef, ((V)((cx_2611 + (((ToNum(Call(R_2537, V.Undef)) - 0.5) * w_2613) * 0.8)))), ((V)((TH_2531 + 0.05))), ((V)((cz_2612 + (((ToNum(Call(R_2537, V.Undef)) - 0.5) * d_2614) * 0.7)))), ((V)((26D + (ToNum(Call(R_2537, V.Undef)) * 30D)))), ((V)(0.15)), ((V)(0.9)), vein_2528, Lit(ref _sh[419], _ln[419], ((V)(((ToNum(Call(R_2537, V.Undef)) - 0.5) * 1.6))), ((V)(0D)), ((V)(1D)))));
}, 0, "", true));
door_2616 = Fn((V _arrowThis2635, int _argc2626, V x_2632, V z_2633, V ax_2634, V _a2631, V[] _rest2627) => {
MC[] _mc2636 = _mc;
if (SEqS(ax_2634, "z")) {
PushC(o_2593, ref _mc2636[304], Call(slab_16, V.Undef, x_2632, ((V)(10D)), Add(z_2633, ((V)(0.3))), ((V)(34D)), ((V)(40D)), ((V)(1D)), Call(shade_22, V.Undef, cab_2529, ((V)(1.12))), Lit(ref _sh[420], _ln[420], ((V)(2D)), ((V)((Truthy(obs_2525) ? "paint" : "wood"))))));
InvokeC(Arr(((V)((-8D))), ((V)(0D)), ((V)(8D))), "forEach", ref _mc2636[306], Fn((V _arrowThis2644, int _argc2637, V t_2643, V _a2640, V _a2641, V _a2642, V[] _rest2638) => {
MC[] _mc2645 = _mc;
return PushC(o_2593, ref _mc2645[305], Call(slab_16, V.Undef, Add(x_2632, t_2643), ((V)(13D)), Add(z_2633, ((V)(1.4))), ((V)(1.2)), ((V)(34D)), ((V)(0.6)), Call(shade_22, V.Undef, cab_2529, ((V)(0.82))), Lit(ref _sh[421], _ln[421], ((V)(0D)), ((V)(1D)))));
}, 1, "", true));
PushC(o_2593, ref _mc2636[307], Call(box_12, V.Undef, Add(x_2632, ((V)(13D))), ((V)(26D)), Add(z_2633, ((V)(2.2))), ((V)(2D)), ((V)(14D)), ((V)(2D)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[422], _ln[422], ((V)(1D))))));
} else {
PushC(o_2593, ref _mc2636[308], Call(slabX_17, V.Undef, Add(x_2632, ((V)(0.3))), ((V)(10D)), z_2633, ((V)(1D)), ((V)(40D)), ((V)(34D)), Call(shade_22, V.Undef, cab_2529, ((V)(1.12))), Lit(ref _sh[423], _ln[423], ((V)(2D)))));
InvokeC(Arr(((V)((-8D))), ((V)(0D)), ((V)(8D))), "forEach", ref _mc2636[310], Fn((V _arrowThis2653, int _argc2646, V t_2652, V _a2649, V _a2650, V _a2651, V[] _rest2647) => {
MC[] _mc2654 = _mc;
return PushC(o_2593, ref _mc2654[309], Call(slabX_17, V.Undef, Add(x_2632, ((V)(1.4))), ((V)(13D)), Add(z_2633, t_2652), ((V)(0.6)), ((V)(34D)), ((V)(1.2)), Call(shade_22, V.Undef, cab_2529, ((V)(0.82))), Lit(ref _sh[424], _ln[424], ((V)(1D)))));
}, 1, "", true));
PushC(o_2593, ref _mc2636[311], Call(box_12, V.Undef, Add(x_2632, ((V)(2.2))), ((V)(26D)), ((V)((ToNum(z_2633) - 13D))), ((V)(2D)), ((V)(14D)), ((V)(2D)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[425], _ln[425], ((V)(1D))))));
}
return default;
}, 3, "", true);
if (!(Truthy(leg_2615))) {
double n_2655 = 0;
double pw_2656 = 0;
n_2655 = Round((w_2613 / 38D));
pw_2656 = (w_2613 / n_2655);
Call(rep_36, V.Undef, ((V)(n_2655)), Fn((V _arrowThis2664, int _argc2657, V i_2663, V _a2660, V _a2661, V _a2662, V[] _rest2658) => {
MC[] _mc2675 = _mc;
V x_2665 = default;
x_2665 = Add(x0_2603, ((V)((pw_2656 * ToNum(Add(i_2663, ((V)(0.5))))))));
if (Truthy(InvokeC(SEG_2532, "some", ref _mc2675[312], Fn((V _arrowThis2674, int _argc2666, V s_2672, V j_2673, V _a2670, V _a2671, V[] _rest2667) => {
return (((!SEq(j_2673, si_2600) && GtN(x_2665, (ToNum(GetI(s_2672, 0)) - 4D))) && Lt(x_2665, Add(GetI(s_2672, 1), ((V)(4D))))) ? V.True : V.False);
}, 2, "", true)))) {
return default;
}
Call(door_2616, V.Undef, x_2665, z1_2609, ((V)("z")));
return default;
}, 1, "", true));
} else {
if (LtN(x0_2603, 0D)) {
double n_2676 = 0;
double pz_2677 = 0;
n_2676 = Round((ToNum(Add(z1_2609, ((V)(16D)))) / 38D));
pz_2677 = (ToNum(Add(z1_2609, ((V)(16D)))) / n_2676);
Call(rep_36, V.Undef, ((V)(n_2676)), Fn((V _arrowThis2685, int _argc2678, V i_2684, V _a2681, V _a2682, V _a2683, V[] _rest2679) => {
return Call(door_2616, V.Undef, x1_2605, ((V)(((-16D) + (pz_2677 * ToNum(Add(i_2684, ((V)(0.5)))))))), ((V)("x")));
}, 1, "", true));
}
PushC(o_2593, ref _mc2617[313], Call(box_12, V.Undef, ((V)(cx_2611)), ((V)(0D)), Add(z1_2609, ((V)(2.4))), ((V)((w_2613 + 4D))), ((V)(TH_2531)), ((V)(4.8)), top_2527, Lit(ref _sh[426], _ln[426], ((V)(1D)), ((V)("cer")))));
}
if (SEqS(shp_2526, "I")) {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2617[315], Fn((V _arrowThis2693, int _argc2686, V sg_2692, V _a2689, V _a2690, V _a2691, V[] _rest2687) => {
MC[] _mc2694 = _mc;
return PushC(o_2593, ref _mc2694[314], Call(box_12, V.Undef, ((V)((ToNum(sg_2692) * ((w_2613 / 2D) + 2.4)))), ((V)(0D)), ((V)(cz_2612)), ((V)(4.8)), ((V)(TH_2531)), ((V)((d_2614 + 4D))), top_2527, Lit(ref _sh[427], _ln[427], ((V)(1D)), ((V)("cer")))));
}, 1, "", true));
}
return default;
}, 2, "", true));
if (Truthy(GetC(S_2522, "sink", ref _ic2696[200]))) {
double sx_2697 = 0;
sx_2697 = 30D;
Invoke(o_2593, "push", Call(box_12, V.Undef, ((V)(sx_2697)), ((V)((TH_2531 - 0.6))), ((V)((-44D))), ((V)(46D)), ((V)(0.8)), ((V)(28D)), ((V)("#16181c")), Lit(ref _sh[428], _ln[428], ((V)(5D)))), Call(box_12, V.Undef, ((V)(sx_2697)), ((V)((TH_2531 - 0.2))), ((V)((-44D))), ((V)(40D)), ((V)(0.5)), ((V)(22D)), ((V)("#7ad8ff")), Call(em_26, V.Undef, Lit(ref _sh[429], _ln[429], ((V)(4D)), ((V)(0.75))))), Call(cyl_14, V.Undef, ((V)(sx_2697)), ((V)(TH_2531)), ((V)((-61D))), ((V)(2.2)), ((V)(26D)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[430], _ln[430], ((V)(8D))))), Call(solid_11, V.Undef, Lit(ref _sh[431], _ln[431], ((V)("x")), ((V)("arc")), Arr(((V)((-52D))), ((V)((TH_2531 + 24D)))), ((V)(9D)), ((V)(9D)), ((V)(2.2)), ((V)(0D)), ((V)(PI_32)), ((V)(10D)), Arr(Arr(((V)((sx_2697 - 1.1))), ((V)(0D))), Arr(((V)((sx_2697 + 1.1))), ((V)(0D)))), hw_2530, ((V)("metal")))), Call(cyl_14, V.Undef, ((V)(sx_2697)), ((V)((TH_2531 + 19D))), ((V)((-43D))), ((V)(1.6)), ((V)(5D)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[432], _ln[432], ((V)(6D))))), Call(cyl_14, V.Undef, ((V)((sx_2697 + 14D))), ((V)(TH_2531)), ((V)((-60D))), ((V)(1.8)), ((V)(14D)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[433], _ln[433], ((V)(6D))))), Call(ball_15, V.Undef, ((V)((sx_2697 + 14D))), ((V)((TH_2531 + 14D))), ((V)((-60D))), ((V)(2.4)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[434], _ln[434], ((V)(3D))))));
}
if (Truthy(GetC(S_2522, "prep", ref _ic2696[201]))) {
Invoke(o_2593, "push", Call(box_12, V.Undef, ((V)(46D)), ((V)((TH_2531 - 0.4))), ((V)(0D)), ((V)(26D)), ((V)(0.8)), ((V)(22D)), ((V)("#16181c")), Lit(ref _sh[435], _ln[435], ((V)(4D)))), Call(cyl_14, V.Undef, ((V)(46D)), ((V)(TH_2531)), ((V)((-16D))), ((V)(1.8)), ((V)(20D)), hw_2530, Call(mt_35, V.Undef, Lit(ref _sh[436], _ln[436], ((V)(8D))))), Call(solid_11, V.Undef, Lit(ref _sh[437], _ln[437], ((V)("x")), ((V)("arc")), Arr(((V)((-9D))), ((V)((TH_2531 + 18D)))), ((V)(7D)), ((V)(7D)), ((V)(1.8)), ((V)(0D)), ((V)(PI_32)), ((V)(10D)), Arr(Arr(((V)(45D)), ((V)(0D))), Arr(((V)(47D)), ((V)(0D)))), hw_2530, ((V)("metal")))), Call(cyl_14, V.Undef, ((V)((-30D))), ((V)(TH_2531)), ((V)(4D)), ((V)(14D)), ((V)(8D)), ((V)("#f4f1ec")), Lit(ref _sh[438], _ln[438], ((V)(16D)), ((V)("cer")))), Call(ball_15, V.Undef, ((V)((-34D))), ((V)((TH_2531 + 6D))), ((V)(2D)), ((V)(4D)), ((V)("#d9363b"))), Call(ball_15, V.Undef, ((V)((-26D))), ((V)((TH_2531 + 6D))), ((V)(6D)), ((V)(4D)), ((V)("#f2932c"))));
}
if (Truthy(GetC(S_2522, "tep", ref _ic2696[202]))) {
InvokeSpread(o_2593, "push", new ArrBuilder().Add(Call(box_12, V.Undef, ((V)((-30D))), ((V)((TH_2531 + 0.4))), ((V)(0D)), ((V)(76D)), ((V)(1.8)), ((V)(50D)), ((V)("#a8b0b6")), Call(mt_35, V.Undef, Lit(ref _sh[439], _ln[439], ((V)(2D)))))).Spread(InvokeC(Arr(Arr(((V)((-44D))), ((V)((-8D)))), Arr(((V)((-36D))), ((V)(8D))), Arr(((V)((-22D))), ((V)((-4D)))), Arr(((V)((-16D))), ((V)(10D)))), "map", ref _mc2695[317], Fn((V _arrowThis2710, int _argc2698, V _a2700, V i_2704, V _a2702, V _a2703, V[] _rest2699) => {
V x_2707 = default;
V z_2709 = default;
{ V _t2705 = ListOf(_a2700);
{ V _t2706 = GetIdx(_t2705, 0D);
x_2707 = _t2706; }
{ V _t2708 = GetIdx(_t2705, 1D);
z_2709 = _t2708; }
}
return Call(arcW_18, V.Undef, x_2707, ((V)((TH_2531 + 2.2))), z_2709, ((V)(4D)), ((V)(4D)), ((V)(1.8)), ((V)(2.2)), ((V)(0D)), ((V)((PI_32 * 1.5))), ((V)("#f2935a")), Lit(ref _sh[440], _ln[440], ((V)(6D))));
}, 2, "", true))).Add(Call(ball_15, V.Undef, ((V)((-28D))), ((V)((TH_2531 + 1.8))), ((V)((-12D))), ((V)(3D)), ((V)("#6aa65a")), Lit(ref _sh[441], _ln[441], ((V)(0.6))))).Add(Call(box_12, V.Undef, ((V)(50D)), ((V)(TH_2531)), ((V)(8D)), ((V)(28D)), ((V)(1.6)), ((V)(24D)), ((V)("#16181c")), Call(mt_35, V.Undef, Lit(ref _sh[442], _ln[442], ((V)(3D)))))).Add(Call(box_12, V.Undef, ((V)(50D)), ((V)((TH_2531 + 1.6))), ((V)(8D)), ((V)(20D)), ((V)(0.4)), ((V)(16D)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[443], _ln[443], ((V)(2D)), ((V)(0.5)))))).V);
}
return o_2593;
return default;
}, 1, "build", true), Fn((V _arrowThis2718, int _argc2711, V c_2717, V _a2714, V _a2715, V _a2716, V[] _rest2712) => {
MC[] _mc2729 = _mc;
IC[] _ic2720 = _ic;
JsStrBuf f_2719 = null;
f_2719 = JsStrBuf.Local("");
if (Truthy(GetC(S_2522, "sink", ref _ic2720[203]))) {
f_2719.S("<g transform=\"").V(Call(planeH_45, V.Undef, GetC(c_2717, "p", ref _ic2720[204]), ((V)((TH_2531 + 0.4))))).S(" translate(30 -44)\">").V(InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis2728, int _argc2721, V i_2727, V _a2724, V _a2725, V _a2726, V[] _rest2722) => {
return ((V)(JsStrBuf.Begin().S("<ellipse rx=\"2\" ry=\"2\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\">").V(Call(an_37, V.Undef, ((V)("rx")), ((V)("2;16")), ((V)(1.8)), ((V)(((-ToNum(i_2727)) * 0.6))))).V(Call(an_37, V.Undef, ((V)("ry")), ((V)("2;9")), ((V)(1.8)), ((V)(((-ToNum(i_2727)) * 0.6))))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;0")), ((V)(1.8)), ((V)(((-ToNum(i_2727)) * 0.6))))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc2729[318], ((V)("")))).S("</g>").V(Call(steam_49, V.Undef, c_2717, ((V)(44D)), ((V)((TH_2531 + 16D))), ((V)((-60D))), ((V)(0.6)), ((V)(2D))));
}
if (Truthy(GetC(S_2522, "tep", ref _ic2720[205]))) {
f_2719.V(Call(steam_49, V.Undef, c_2717, ((V)((-36D))), ((V)((TH_2531 + 4D))), ((V)(0D)), ((V)(0.9)), ((V)(4D)))).S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_2717, "p", ref _ic2720[206]), ((V)(20.4)), ((V)((TH_2531 + 1.4))))).S(" translate(50 0)\"><text x=\"0\" y=\"0\" text-anchor=\"middle\" font-family=\"Arial, sans-serif\" font-weight=\"700\" font-size=\"3\" fill=\"#8fe8ff\">").S("0.42 kg").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;0.4;1")), ((V)(1.2)))).S("</text></g>");
}
if (Truthy(GetC(S_2522, "lift", ref _ic2720[207]))) {
f_2719.V(InvokeC(Call(rep_36, V.Undef, ((V)(3D)), Fn((V _arrowThis2737, int _argc2730, V i_2736, V _a2733, V _a2734, V _a2735, V[] _rest2731) => {
return Call(spark_51, V.Undef, c_2717, ((V)(((-40D) + (ToNum(i_2736) * 30D)))), ((V)((TH_2531 + 50D))), ((V)((-52D))), ((V)(0.7)), ((V)(((-ToNum(i_2736)) * 0.6))), ((V)("#ffe9a0")));
}, 1, "", true)), "join", ref _mc2729[319], ((V)(""))));
}
return Lit(ref _sh[444], _ln[444], ((V)(f_2719.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic245[208]);
SetC(N_24, "robotCart", Fn((V _arrowThis2745, int _argc2738, V S_2744, V _a2741, V _a2742, V _a2743, V[] _rest2739) => {
return Lit(ref _sh[463], _ln[463], ((V)(56D)), ((V)(42D)), ((V)(1D)), Arr(((V)(44D)), ((V)(6D)), ((V)(44D)), ((V)(0D))), Fn((V _arrowThis2754, int _argc2746, V p_2752, V s_2753, V _a2750, V _a2751, V[] _rest2747) => {
Tup v_2755 = default;
Tup o_2756 = default;
V dx_2757 = default;
V dy_2758 = default;
v_2755 = CallT(p_2752, V.Undef, ((V)(36D)), ((V)(0D)), ((V)(0D)));
o_2756 = CallT(p_2752, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_2757 = Call(f1_23, V.Undef, ((V)((ToNum(v_2755.Get(0)) - ToNum(o_2756.Get(0))))));
dy_2758 = Call(f1_23, V.Undef, ((V)((ToNum(v_2755.Get(1)) - ToNum(o_2756.Get(1))))));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_38, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("-").V(dx_2757).S(" -").V(dy_2758).S(";").V(dx_2757).S(" ").V(dy_2758).S(";").V(dx_2757).S(" ").V(dy_2758).S(";-").V(dx_2757).S(" -").V(dy_2758).S(";-").V(dx_2757).S(" -").V(dy_2758).End())), ((V)(8D)), ((V)(0D)), ((V)("0;0.42;0.5;0.92;1")))).V(s_2753).S("</g>").End()));
return default;
}, 2, "wrap", true), Arr(Lit(ref _sh[449], _ln[449], Fn((V _arrowThis2765, int _argc2759, V _a2761, V _a2762, V _a2763, V _a2764, V[] _rest2760) => {
return Arr(Call(ball_15, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((-6D))), ((V)(13D)), ((V)("#f1eee8")), Lit(ref _sh[446], _ln[446], ((V)(0.8)), ((V)(6D)), ((V)(16D)), ((V)("cer")))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(4.4)), ((V)(18D)), ((V)(9D)), ((V)(1D)), ((V)("#1d2030")), Lit(ref _sh[447], _ln[447], ((V)(4D)))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(78D)), ((V)((-6D))), ((V)(0.6)), ((V)(7D)), ((V)("#9aa3a8")), Lit(ref _sh[448], _ln[448], ((V)(4D)))), Call(ball_15, V.Undef, ((V)(0D)), ((V)(84D)), ((V)((-6D))), ((V)(1.8)), ((V)("#8fe8ff")), Call(em_26, V.Undef)));
}, 0, "build", true), Fn((V _arrowThis2774, int _argc2766, V p_2772, V s_2773, V _a2770, V _a2771, V[] _rest2767) => {
return Call(about_40, V.Undef, Call(p_2772, V.Undef, ((V)(0D)), ((V)(58D)), ((V)((-6D)))), Call(at_38, V.Undef, ((V)("rotate")), ((V)("-6;6;-6")), ((V)(3D))), s_2773);
}, 2, "wrap", true))), Fn((V _arrowThis2782, int _argc2775, V P_2781, V _a2778, V _a2779, V _a2780, V[] _rest2776) => {
MC[] _mc2795 = _mc;
return new ArrBuilder().Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(46D)), ((V)(10D)), ((V)(34D)), ((V)("#3a3c48")), Call(mt_35, V.Undef, Lit(ref _sh[450], _ln[450], ((V)(8D)))))).Spread(InvokeC(Arr(Arr(((V)((-18D))), ((V)((-13D)))), Arr(((V)(18D)), ((V)((-13D)))), Arr(((V)((-18D))), ((V)(13D))), Arr(((V)(18D)), ((V)(13D)))), "map", ref _mc2795[320], Fn((V _arrowThis2794, int _argc2783, V _a2785, V _a2786, V _a2787, V _a2788, V[] _rest2784) => {
V x_2791 = default;
V z_2793 = default;
{ V _t2789 = ListOf(_a2785);
{ V _t2790 = GetIdx(_t2789, 0D);
x_2791 = _t2790; }
{ V _t2792 = GetIdx(_t2789, 1D);
z_2793 = _t2792; }
}
return Call(ball_15, V.Undef, x_2791, ((V)(0D)), z_2793, ((V)(5D)), ((V)("#1d1d20")), Lit(ref _sh[451], _ln[451], ((V)(4D)), ((V)(12D))));
}, 1, "", true))).Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(16D)), ((V)((-6D))), ((V)(9D)), ((V)(42D)), ((V)("#f1eee8")), Lit(ref _sh[452], _ln[452], ((V)(14D)), ((V)("cer"))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(30D)), ((V)(6D)), ((V)(44D)), ((V)(2.4)), ((V)(30D)), CH_29, Call(mt_35, V.Undef, Lit(ref _sh[453], _ln[453], ((V)(3D)))))).Add(Call(box_12, V.Undef, ((V)(0D)), ((V)(46D)), ((V)(6D)), ((V)(40D)), ((V)(2.4)), ((V)(28D)), CH_29, Call(mt_35, V.Undef, Lit(ref _sh[454], _ln[454], ((V)(3D)))))).Add(Call(cyl_14, V.Undef, ((V)((-10D))), ((V)(32.4)), ((V)(8D)), ((V)(7D)), ((V)(1.2)), WH_30, Lit(ref _sh[455], _ln[455], ((V)(14D)), ((V)("cer"))))).Add(Call(ball_15, V.Undef, ((V)((-10D))), ((V)(33.4)), ((V)(8D)), ((V)(3.6)), ((V)("#e88a3a")), Lit(ref _sh[456], _ln[456], ((V)(0.6))))).Add(Call(cyl_14, V.Undef, ((V)(10D)), ((V)(32.4)), ((V)(6D)), ((V)(6D)), ((V)(1.2)), WH_30, Lit(ref _sh[457], _ln[457], ((V)(14D))))).Add(Call(ball_15, V.Undef, ((V)(10D)), ((V)(33.4)), ((V)(6D)), ((V)(3D)), ((V)("#6aa65a")), Lit(ref _sh[458], _ln[458], ((V)(0.6))))).Add(Call(cyl_14, V.Undef, ((V)((-8D))), ((V)(48.4)), ((V)(6D)), ((V)(3.2)), ((V)(7D)), ((V)("#cfe8f2")), Lit(ref _sh[459], _ln[459], ((V)(10D)), ((V)(0.8))))).Add(Call(cyl_14, V.Undef, ((V)(8D)), ((V)(48.4)), ((V)(8D)), ((V)(3.2)), ((V)(7D)), ((V)("#cfe8f2")), Lit(ref _sh[460], _ln[460], ((V)(10D)), ((V)(0.8))))).Add(Call(box_12, V.Undef, ((V)((-22D))), ((V)(36D)), ((V)(6D)), ((V)(3D)), ((V)(14D)), ((V)(3D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef))).Add(Call(box_12, V.Undef, ((V)(22D)), ((V)(36D)), ((V)(6D)), ((V)(3D)), ((V)(14D)), ((V)(3D)), ((V)("#9aa3a8")), Call(mt_35, V.Undef))).Add(Call(slabX_17, V.Undef, ((V)(0D)), ((V)(11D)), ((V)(17.4)), ((V)(30D)), ((V)(2D)), ((V)(0.6)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[461], _ln[461], ((V)(1D)))))).V;
}, 1, "build", true), Fn((V _arrowThis2803, int _argc2796, V c_2802, V _a2799, V _a2800, V _a2801, V[] _rest2797) => {
MC[] _mc2806 = _mc;
IC[] _ic2807 = _ic;
V e_2804 = default;
V u_2805 = default;
e_2804 = InvokeC(c_2802, "p", ref _mc2806[321], ((V)(0D)), ((V)(66.5)), ((V)(5.4)));
u_2805 = GetC(c_2802, "k", ref _ic2807[209]);
return Lit(ref _sh[462], _ln[462], ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_38, V.Undef, ((V)("translate")), ((V)("0 0;0 0")), ((V)(1D)))).V(InvokeC(InvokeC(Arr(((V)("-4.4")), ((V)("4.4"))), "map", ref _mc2806[322], Fn((V _arrowThis2815, int _argc2808, V x_2814, V _a2811, V _a2812, V _a2813, V[] _rest2809) => {
IC[] _ic2816 = _ic;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, Add(GetI(e_2804, 0), ((V)(((ToNum(x_2814) * ToNum(u_2805)) * 0.866)))))).S("\" cy=\"").V(Call(f1_23, V.Undef, Add(GetI(e_2804, 1), ((V)((((ToNum(x_2814) * ToNum(u_2805)) * 0.5) * ToNum(GetC(X_9, "SA", ref _ic2816[210])))))))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((1.6 * ToNum(u_2805)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((1.8 * ToNum(u_2805)))))).S("\" fill=\"#8fe8ff\">").V(Call(an_37, V.Undef, ((V)("ry")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((1.8 * ToNum(u_2805)))))).S(";").V(Call(f1_23, V.Undef, ((V)((1.8 * ToNum(u_2805)))))).S(";").V(Call(f1_23, V.Undef, ((V)((0.2 * ToNum(u_2805)))))).S(";").V(Call(f1_23, V.Undef, ((V)((1.8 * ToNum(u_2805)))))).End())), ((V)(3.6)), ((V)(0D)), ((V)("0;0.9;0.95;1")))).S("</ellipse>").End()));
}, 1, "", true)), "join", ref _mc2806[323], ((V)("")))).S("</g>").End())));
return default;
}, 1, "fx", true));
}, 1, "", true), ref _ic245[211]);
SetC(N_24, "podSeat", Fn((V _arrowThis2824, int _argc2817, V S_2823, V _a2820, V _a2821, V _a2822, V[] _rest2818) => {
return Lit(ref _sh[471], _ln[471], ((V)(62D)), ((V)(62D)), ((V)(1D)), ((V)("sit")), Arr(Lit(ref _sh[464], _ln[464], ((V)(0D)), ((V)(10D)), ((V)(36D)))), Fn((V _arrowThis2833, int _argc2825, V p_2831, V s_2832, V _a2829, V _a2830, V[] _rest2826) => {
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(bob_47, V.Undef, ((V)(5D)), ((V)(3D)))).V(s_2832).S("</g>").End()));
}, 2, "wrap", true), Arr(((V)(0D)), ((V)(8D)), ((V)(0D)), ((V)(0D))), Fn((V _arrowThis2841, int _argc2834, V c_2840, V _a2837, V _a2838, V _a2839, V[] _rest2835) => {
MC[] _mc2844 = _mc;
IC[] _ic2845 = _ic;
V q_2842 = default;
V u_2843 = default;
q_2842 = InvokeC(c_2840, "p", ref _mc2844[324], ((V)(0D)), ((V)(0D)), ((V)(0D)));
u_2843 = GetC(c_2840, "k", ref _ic2845[212]);
return Lit(ref _sh[465], _ln[465], ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(q_2842, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(q_2842, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((24D * ToNum(u_2843)))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)(((24D * ToNum(u_2843)) * ToNum(GetC(X_9, "SA", ref _ic2845[213]))))))).S("\" fill=\"#8fe8ff\" opacity=\"0.35\">").V(Call(an_37, V.Undef, ((V)("opacity")), ((V)("0.2;0.5;0.2")), ((V)(3D)))).V(Call(an_37, V.Undef, ((V)("rx")), ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, ((V)((22D * ToNum(u_2843)))))).S(";").V(Call(f1_23, V.Undef, ((V)((26D * ToNum(u_2843)))))).S(";").V(Call(f1_23, V.Undef, ((V)((22D * ToNum(u_2843)))))).End())), ((V)(3D)))).S("</ellipse>").End())));
return default;
}, 1, "fx", true), Fn((V _arrowThis2853, int _argc2846, V P_2852, V _a2849, V _a2850, V _a2851, V[] _rest2847) => {
return Arr(Call(ball_15, V.Undef, ((V)(0D)), ((V)(12D)), ((V)(0D)), ((V)(26D)), ((V)("#f1eee8")), Lit(ref _sh[466], _ln[466], ((V)(1.15)), ((V)(8D)), ((V)(20D)), ((V)("cer")))), Call(disc_19, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(17.5)), ((V)(21D)), ((V)(8.6)), Call(shade_22, V.Undef, ((V)("#f1eee8")), ((V)(0.86)))), Call(disc_19, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(19D)), ((V)(18.6)), ((V)(8.4)), ((V)("#d9773f")), Lit(ref _sh[467], _ln[467], ((V)(1D)))), Call(disc_19, V.Undef, ((V)(0D)), ((V)(42D)), ((V)(18.8)), ((V)(19.6)), ((V)(0.8)), ((V)("#ff9d4a")), Call(em_26, V.Undef, Lit(ref _sh[468], _ln[468], ((V)(0.6))))), Call(pillowY_20, V.Undef, ((V)(0D)), ((V)(28D)), ((V)(16D)), ((V)(30D)), ((V)(8D)), ((V)(20D)), ((V)("#e8955a"))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0D)), ((V)(10D)), ((V)(6D)), ((V)("#3a3c48")), Call(mt_35, V.Undef, Lit(ref _sh[469], _ln[469], ((V)(14D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(12D)), ((V)(1D)), ((V)("#8fe8ff")), Call(em_26, V.Undef, Lit(ref _sh[470], _ln[470], ((V)(16D))))));
}, 1, "build", true));
}, 1, "", true), ref _ic245[214]);
SetC(N_24, "diningTable", Fn((V _arrowThis2861, int _argc2854, V S_2860, V _a2857, V _a2858, V _a2859, V[] _rest2855) => {
IC[] _ic2871 = _ic;
V n_2862 = default;
V round_2863 = default;
V marble_2864 = default;
V vein_2865 = default;
V wood_2866 = default;
double TH_2867 = 0;
double W_2868 = 0;
double Dd_2869 = 0;
V gold_2870 = default;
n_2862 = (GetC(S_2860, "n", ref _ic2871[215]) is var _t2872 && Truthy(_t2872) ? _t2872 : ((V)(6D)));
round_2863 = (!(!(Truthy(GetC(S_2860, "round", ref _ic2871[216])))) ? V.True : V.False);
marble_2864 = (GetC(S_2860, "top", ref _ic2871[217]) is var _t2873 && Truthy(_t2873) ? _t2873 : ((V)("#f2efea")));
vein_2865 = (GetC(S_2860, "vein", ref _ic2871[218]) is var _t2874 && Truthy(_t2874) ? _t2874 : ((V)("#c9c1b5")));
wood_2866 = (GetC(S_2860, "wood", ref _ic2871[219]) is var _t2875 && Truthy(_t2875) ? _t2875 : ((V)("#6b4226")));
TH_2867 = 60D;
W_2868 = (Truthy(round_2863) ? 120D : (GeN(n_2862, 8D) ? 236D : 184D));
Dd_2869 = (Truthy(round_2863) ? 120D : 96D);
gold_2870 = GetC(S_2860, "gold", ref _ic2871[220]);
return Lit(ref _sh[490], _ln[490], ((V)((W_2868 + 16D))), ((V)((Dd_2869 + 16D))), ((V)((TH_2867 + 5D))), ((V)((W_2868 * 0.7))), Fn((V _arrowThis2883, int _argc2876, V P_2882, V _a2879, V _a2880, V _a2881, V[] _rest2877) => {
MC[] _mc2895 = _mc;
IC[] _ic2896 = _ic;
V o_2884 = default;
V R_2885 = default;
o_2884 = Arr();
if (Truthy(round_2863)) {
Invoke(o_2884, "push", Call(cyl_14, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(5D)), wood_2866, Lit(ref _sh[472], _ln[472], ((V)(20D)), ((V)("wood")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(10D)), ((V)((TH_2867 - 10D))), wood_2866, Lit(ref _sh[473], _ln[473], ((V)(14D)), Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.4))), Arr(((V)((TH_2867 * 0.3))), ((V)(0D)), ((V)(0.8))), Arr(((V)((TH_2867 - 10D))), ((V)(0D)), ((V)(1.3)))), ((V)("wood")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((TH_2867 - 5D))), ((V)(0D)), ((V)(52D)), ((V)(5D)), wood_2866, Lit(ref _sh[474], _ln[474], ((V)(26D)), ((V)("wood")))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)((TH_2867 - 0.6))), ((V)(0D)), ((V)(60.8)), ((V)(1.2)), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[475], _ln[475], ((V)(28D))))), Call(cyl_14, V.Undef, ((V)(0D)), ((V)(TH_2867)), ((V)(0D)), ((V)(60D)), ((V)(5D)), marble_2864, Lit(ref _sh[476], _ln[476], ((V)(28D)), ((V)("cer")))));
} else {
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc2895[326], Fn((V _arrowThis2893, int _argc2886, V sg_2892, V _a2889, V _a2890, V _a2891, V[] _rest2887) => {
MC[] _mc2894 = _mc;
return InvokeC(o_2884, "push", ref _mc2894[325], Call(box_12, V.Undef, ((V)((ToNum(sg_2892) * ((W_2868 / 2D) - 26D)))), ((V)(0D)), ((V)(0D)), ((V)(14D)), ((V)(5D)), ((V)((Dd_2869 - 20D))), wood_2866, Lit(ref _sh[477], _ln[477], ((V)(2D)), ((V)("wood")))), Call(box_12, V.Undef, ((V)((ToNum(sg_2892) * ((W_2868 / 2D) - 26D)))), ((V)(5D)), ((V)(0D)), ((V)(10D)), ((V)((TH_2867 - 11D))), ((V)(16D)), wood_2866, Lit(ref _sh[478], _ln[478], ((V)(2D)), ((V)("wood")))), Call(box_12, V.Undef, ((V)((ToNum(sg_2892) * ((W_2868 / 2D) - 26D)))), ((V)((TH_2867 - 9D))), ((V)(0D)), ((V)(14D)), ((V)(4D)), ((V)((Dd_2869 - 24D))), wood_2866, Lit(ref _sh[479], _ln[479], ((V)(2D)), ((V)("wood")))));
}, 1, "", true));
InvokeC(o_2884, "push", ref _mc2895[327], Call(slabX_17, V.Undef, ((V)(0D)), ((V)(18D)), ((V)(0D)), ((V)((W_2868 - 60D))), ((V)(5D)), ((V)(5D)), wood_2866, Lit(ref _sh[480], _ln[480], ((V)(2D)), ((V)("wood")))), Call(box_12, V.Undef, ((V)(0D)), ((V)((TH_2867 - 6D))), ((V)(0D)), ((V)((W_2868 - 16D))), ((V)(6D)), ((V)((Dd_2869 - 16D))), wood_2866, Lit(ref _sh[481], _ln[481], ((V)(2D)), ((V)("wood")))), Call(box_12, V.Undef, ((V)(0D)), ((V)((TH_2867 - 0.6))), ((V)(0D)), ((V)((W_2868 + 1.4))), ((V)(1.2)), ((V)((Dd_2869 + 1.4))), GOLD_28, Call(mt_35, V.Undef, Lit(ref _sh[482], _ln[482], ((V)(3D))))), Call(box_12, V.Undef, ((V)(0D)), ((V)(TH_2867)), ((V)(0D)), ((V)(W_2868)), ((V)(5D)), ((V)(Dd_2869)), marble_2864, Lit(ref _sh[483], _ln[483], ((V)(3D)), ((V)("cer")))));
}
R_2885 = Call(rng_55, V.Undef, GetC(S_2860, "nm", ref _ic2896[221]));
Call(rep_36, V.Undef, ((V)((Truthy(round_2863) ? 5D : 8D))), Fn((V _arrowThis2903, int _argc2897, V _a2899, V _a2900, V _a2901, V _a2902, V[] _rest2898) => {
MC[] _mc2904 = _mc;
return PushC(o_2884, ref _mc2904[328], Call(box_12, V.Undef, ((V)((((ToNum(Call(R_2885, V.Undef)) - 0.5) * W_2868) * (Truthy(round_2863) ? 0.6 : 0.8)))), ((V)((TH_2867 + 5.05))), ((V)((((ToNum(Call(R_2885, V.Undef)) - 0.5) * Dd_2869) * 0.6))), ((V)((24D + (ToNum(Call(R_2885, V.Undef)) * 30D)))), ((V)(0.15)), ((V)(0.9)), vein_2865, Lit(ref _sh[484], _ln[484], ((V)(((ToNum(Call(R_2885, V.Undef)) - 0.5) * 1.6))), ((V)(0D)), ((V)(1D)))));
}, 0, "", true));
if (!(Truthy(round_2863))) {
PushC(o_2884, ref _mc2895[329], Call(box_12, V.Undef, ((V)(0D)), ((V)((TH_2867 + 5.2))), ((V)(0D)), ((V)((W_2868 * 0.62))), ((V)(0.6)), ((V)(26D)), ((V)((Truthy(gold_2870) ? "#7f2030" : "#9fb58c"))), Lit(ref _sh[485], _ln[485], ((V)(2D)), ((V)("fab")))));
}
InvokeC(o_2884, "push", ref _mc2895[330], Call(cyl_14, V.Undef, ((V)((-16D))), ((V)((TH_2867 + 5D))), ((V)(0D)), ((V)(2.4)), ((V)(16D)), ((V)("#fff6e2")), Lit(ref _sh[486], _ln[486], ((V)(10D)))), Call(cyl_14, V.Undef, ((V)(16D)), ((V)((TH_2867 + 5D))), ((V)(0D)), ((V)(2.4)), ((V)(13D)), ((V)("#fff6e2")), Lit(ref _sh[487], _ln[487], ((V)(10D)))), Call(ball_15, V.Undef, ((V)((-16D))), ((V)((TH_2867 + 21D))), ((V)(0D)), ((V)(1.6)), ((V)("#ffd66b")), Call(em_26, V.Undef, Lit(ref _sh[488], _ln[488], ((V)(1.5))))), Call(ball_15, V.Undef, ((V)(16D)), ((V)((TH_2867 + 18D))), ((V)(0D)), ((V)(1.6)), ((V)("#ffd66b")), Call(em_26, V.Undef, Lit(ref _sh[489], _ln[489], ((V)(1.5))))));
return o_2884;
return default;
}, 1, "build", true));
return default;
}, 1, "", true), ref _ic245[222]);
PALS_58 = Arr(Lit(ref _sh[491], _ln[491], ((V)("Party")), NE_27), Lit(ref _sh[492], _ln[492], ((V)("Ocean")), Arr(((V)("#4fe0d0")), ((V)("#6ac8ff")), ((V)("#3f7fc8")), ((V)("#8f7bff")))), Lit(ref _sh[493], _ln[493], ((V)("Sunset")), Arr(((V)("#ffd66b")), ((V)("#ff9d4a")), ((V)("#ff6a4a")), ((V)("#ffb36a")))), Lit(ref _sh[494], _ln[494], ((V)("Aurora")), Arr(((V)("#a6f06a")), ((V)("#4fe0d0")), ((V)("#8f7bff")), ((V)("#6ac8ff")))), Lit(ref _sh[495], _ln[495], ((V)("Ice")), Arr(((V)("#ffffff")), ((V)("#bfe4ff")), ((V)("#6ac8ff")), ((V)("#d8f0ff")))));
MODES_59 = Arr(((V)("Wave")), ((V)("Pulse")), ((V)("Rainbow")), ((V)("Chase")));
SetC(N_24, "ledRig", Fn((V _arrowThis2912, int _argc2905, V S_2911, V _a2908, V _a2909, V _a2910, V[] _rest2906) => {
MC[] _mc2923 = _mc;
IC[] _ic2921 = _ic;
V pal_2913 = default;
V mode_2914 = default;
V lv_2915 = default;
V vals_2916 = default;
V ca_2917 = default;
V sa_2918 = default;
V grid_2919 = default;
V rig_2920 = default;
pal_2913 = (GetC(S_2911, "pal", ref _ic2921[223]) is var _t2922 && Truthy(_t2922) ? _t2922 : NE_27);
mode_2914 = (Truthy(InvokeC(MODES_59, "includes", ref _mc2923[331], GetC(S_2911, "st", ref _ic2921[225]))) ? GetC(S_2911, "st", ref _ic2921[224]) : ((V)("Wave")));
lv_2915 = (GetC(S_2911, "lv", ref _ic2921[226]) is var _t2924 && Truthy(_t2924) ? _t2924 : ((V)(3D)));
vals_2916 = InvokeC(InvokeC(pal_2913, "concat", ref _mc2923[332], GetI(pal_2913, 0)), "join", ref _mc2923[333], ((V)(";")));
ca_2917 = Fn((V _arrowThis2934, int _argc2925, V i_2931, V j_2932, V n_2933, V _a2930, V[] _rest2926) => {
double b_2935 = 0;
b_2935 = (SEqS(mode_2914, "Wave") ? ((-ToNum(i_2931)) * 0.18) : (SEqS(mode_2914, "Rainbow") ? ((-ToNum(Add(i_2931, j_2932))) * 0.16) : (SEqS(mode_2914, "Chase") ? ((-(ToNum(Add(i_2931, ((V)((ToNum(j_2932) * 7D))))) % ToNum(n_2933))) * 0.09) : 0D)));
return Add(Call(an_37, V.Undef, ((V)("fill")), vals_2916, ((V)(3D)), ((V)(b_2935))), (SEqS(mode_2914, "Pulse") ? Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(1.1)), ((V)(((-ToNum(j_2932)) * 0.12)))) : (SEqS(mode_2914, "Chase") ? Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;0.35;1")), ((V)(0.9)), ((V)(b_2935))) : ((V)("")))));
return default;
}, 3, "", true);
sa_2918 = Fn((V _arrowThis2943, int _argc2936, V i_2942, V _a2939, V _a2940, V _a2941, V[] _rest2937) => {
return Add(Call(an_37, V.Undef, ((V)("stroke")), vals_2916, ((V)(3D)), ((V)((SEqS(mode_2914, "Pulse") ? 0D : ((-ToNum(i_2942)) * 0.5))))), (SEqS(mode_2914, "Pulse") ? Call(an_37, V.Undef, ((V)("opacity")), ((V)("1;0.3;1")), ((V)(1.1))) : ((V)(""))));
}, 1, "", true);
grid_2919 = Fn((V _arrowThis2957, int _argc2944, V c_2950, V z_2951, V y_2952, V cw_2953, V[] _rest2945) => {
IC[] _ic2963 = _ic;
JsStrBuf g_2958 = null;
V chh_2954 = default;
V nx_2955 = default;
V ny_2956 = default;
chh_2954 = (_argc2944 > 4 ? _rest2945[0] : V.Undef);
nx_2955 = (_argc2944 > 5 ? _rest2945[1] : V.Undef);
ny_2956 = (_argc2944 > 6 ? _rest2945[2] : V.Undef);
g_2958 = JsStrBuf.Local("");
{
double j_2959 = 0;
j_2959 = 0D;
while (true) {
if (!(Lt(((V)(j_2959)), ny_2956))) break;
{
double i_2961 = 0;
i_2961 = 0D;
while (true) {
if (!(Lt(((V)(i_2961)), nx_2955))) break;
g_2958.S("<rect x=\"").V(Call(f1_23, V.Undef, ((V)((((((-ToNum(nx_2955)) * ToNum(cw_2953)) / 2D) + (i_2961 * ToNum(cw_2953))) + 0.6))))).S("\" y=\"").V(Call(f1_23, V.Undef, ((V)(((j_2959 * ToNum(chh_2954)) + 0.6))))).S("\" width=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(cw_2953) - 1.2))))).S("\" height=\"").V(Call(f1_23, V.Undef, ((V)((ToNum(chh_2954) - 1.2))))).S("\" rx=\"1\" fill=\"").V(GetIdx(pal_2913, ((i_2961 + j_2959) % ToNum(GetLen(pal_2913))))).S("\">").V(Call(ca_2917, V.Undef, ((V)(i_2961)), ((V)(j_2959)), ((V)((ToNum(nx_2955) * ToNum(ny_2956)))))).S("</rect>");
i_2961++;
}
}
j_2959++;
}
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(plane_44, V.Undef, GetC(c_2950, "p", ref _ic2963[227]), z_2951, y_2952)).S("\" filter=\"url(#gw)\">").S(g_2958.Str).S("</g>").End()));
return default;
}, 7, "", true);
if (LeN(lv_2915, 2D)) {
return Lit(ref _sh[499], _ln[499], ((V)(162D)), ((V)(10D)), ((V)("wall")), FnTup((V _arrowThis2971, int _argc2964, V P_2970, V _a2967, V _a2968, V _a2969, V[] _rest2965) => {
return new Tup(Call(slabX_17, V.Undef, ((V)(0D)), ((V)(62D)), ((V)(0D)), ((V)(154D)), ((V)(4D)), ((V)(6D)), ((V)("#2c2d31")), Call(mt_35, V.Undef)), Call(slabX_17, V.Undef, ((V)(0D)), ((V)(61D)), ((V)(3.4)), ((V)(152D)), ((V)(2.2)), ((V)(1.2)), ((V)("#f4f8fb")), Lit(ref _sh[496], _ln[496], ((V)(1D)))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-1.4))), ((V)(160D)), ((V)(0.6)), ((V)(0.4)), ((V)("#000000")), Lit(ref _sh[497], _ln[497], ((V)(0.01)), ((V)(1D)))));
}, 1, "build", true), Fn((V _arrowThis2979, int _argc2972, V c_2978, V _a2975, V _a2976, V _a2977, V[] _rest2973) => {
MC[] _mc2994 = _mc;
IC[] _ic2995 = _ic;
JsStrBuf g_2980 = null;
V w_2981 = default;
g_2980 = new JsStrBuf("");
Call(rep_36, V.Undef, ((V)(16D)), Fn((V _arrowThis2989, int _argc2982, V i_2988, V _a2985, V _a2986, V _a2987, V[] _rest2983) => {
MC[] _mc2992 = _mc;
IC[] _ic2993 = _ic;
V a_2990 = default;
V b_2991 = default;
a_2990 = InvokeC(c_2978, "p", ref _mc2992[334], ((V)(((-76D) + (ToNum(i_2988) * 9.5)))), ((V)(62.6)), ((V)(4.2)));
b_2991 = InvokeC(c_2978, "p", ref _mc2992[335], ((V)(((-76D) + (ToNum(Add(i_2988, ((V)(1D)))) * 9.5)))), ((V)(62.6)), ((V)(4.2)));
g_2980.S("<path d=\"M").V(Call(P2_39, V.Undef, a_2990)).S("L").V(Call(P2_39, V.Undef, b_2991)).S("\" stroke-width=\"").V(Call(f1_23, V.Undef, ((V)((2.4 * ToNum(GetC(c_2978, "k", ref _ic2993[228]))))))).S("\" stroke-linecap=\"round\" stroke=\"").V(GetIdx(pal_2913, (ToNum(i_2988) % ToNum(GetLen(pal_2913))))).S("\">").V(Call(sa_2918, V.Undef, i_2988)).S("</path>");
return default;
}, 1, "", true));
w_2981 = InvokeC(c_2978, "p", ref _mc2994[336], ((V)(0D)), ((V)(82D)), ((V)(0D)));
return Lit(ref _sh[498], _ln[498], GLOW_48, ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(w_2981, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(w_2981, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((84D * ToNum(GetC(c_2978, "k", ref _ic2995[229]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((20D * ToNum(GetC(c_2978, "k", ref _ic2995[230]))))))).S("\" fill=\"").V(GetI(pal_2913, 0)).S("\" opacity=\"0.28\">").V(Call(an_37, V.Undef, ((V)("fill")), vals_2916, ((V)(3D)))).S("</ellipse><g filter=\"url(#gw)\">").S(g_2980.Str).S("</g>").End())));
return default;
}, 1, "fx", true));
}
if (SEqN(lv_2915, 3D)) {
return Lit(ref _sh[503], _ln[503], ((V)(154D)), ((V)(10D)), ((V)("wall")), FnTup((V _arrowThis3003, int _argc2996, V P_3002, V _a2999, V _a3000, V _a3001, V[] _rest2997) => {
return new Tup(Call(slab_16, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((-2D))), ((V)(150D)), ((V)(100D)), ((V)(4D)), ((V)("#14151c")), Call(mt_35, V.Undef, Lit(ref _sh[500], _ln[500], ((V)(4D))))), Call(slab_16, V.Undef, ((V)(0D)), ((V)(6D)), ((V)(0.2)), ((V)(138D)), ((V)(88D)), ((V)(0.6)), ((V)("#0a0b10")), Lit(ref _sh[501], _ln[501], ((V)(2D)), ((V)(1D)))));
}, 1, "build", true), Fn((V _arrowThis3011, int _argc3004, V c_3010, V _a3007, V _a3008, V _a3009, V[] _rest3005) => {
return Lit(ref _sh[502], _ln[502], GLOW_48, Call(grid_2919, V.Undef, c_3010, ((V)(0.9)), ((V)(93D)), ((V)(9.8)), ((V)(10.8)), ((V)(14D)), ((V)(8D))));
}, 1, "fx", true));
}
rig_2920 = Fn((V _arrowThis3019, int _argc3012, V P_3018, V _a3015, V _a3016, V _a3017, V[] _rest3013) => {
MC[] _mc3057 = _mc;
V o_3020 = default;
o_3020 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc3057[342], Fn((V _arrowThis3028, int _argc3021, V s_3027, V _a3024, V _a3025, V _a3026, V[] _rest3022) => {
MC[] _mc3029 = _mc;
PushC(o_3020, ref _mc3029[337], Call(box_12, V.Undef, ((V)((ToNum(s_3027) * 80D))), ((V)(0D)), ((V)(0D)), ((V)(16D)), ((V)(6D)), ((V)(30D)), ((V)("#2c2d31")), Call(mt_35, V.Undef, Lit(ref _sh[504], _ln[504], ((V)(2D))))));
InvokeC(Arr(((V)((-4D))), ((V)(4D))), "forEach", ref _mc3029[340], Fn((V _arrowThis3037, int _argc3030, V dx_3036, V _a3033, V _a3034, V _a3035, V[] _rest3031) => {
MC[] _mc3047 = _mc;
return InvokeC(Arr(((V)((-4D))), ((V)(4D))), "forEach", ref _mc3047[339], Fn((V _arrowThis3045, int _argc3038, V dz_3044, V _a3041, V _a3042, V _a3043, V[] _rest3039) => {
MC[] _mc3046 = _mc;
return PushC(o_3020, ref _mc3046[338], Call(cyl_14, V.Undef, Add(((V)((ToNum(s_3027) * 80D))), dx_3036), ((V)(6D)), dz_3044, ((V)(1D)), ((V)(150D)), CH_29, Call(mt_35, V.Undef, Lit(ref _sh[505], _ln[505], ((V)(6D))))));
}, 1, "", true));
}, 1, "", true));
Call(rep_36, V.Undef, ((V)(6D)), Fn((V _arrowThis3055, int _argc3048, V i_3054, V _a3051, V _a3052, V _a3053, V[] _rest3049) => {
MC[] _mc3056 = _mc;
return PushC(o_3020, ref _mc3056[341], Call(box_12, V.Undef, ((V)((ToNum(s_3027) * 80D))), ((V)((18D + (ToNum(i_3054) * 24D)))), ((V)(0D)), ((V)(10D)), ((V)(1.4)), ((V)(10D)), CH_29, Call(mt_35, V.Undef, Lit(ref _sh[506], _ln[506], ((V)(0D))))));
}, 1, "", true));
return default;
}, 1, "", true));
InvokeSpread(o_3020, "push", new ArrBuilder().Add(Call(slabX_17, V.Undef, ((V)(0D)), ((V)(154D)), ((V)(0D)), ((V)(172D)), ((V)(7D)), ((V)(8D)), ((V)("#3a3c48")), Call(mt_35, V.Undef, Lit(ref _sh[507], _ln[507], ((V)(1D)))))).Spread(InvokeC(Arr(((V)((-40D))), ((V)(0D)), ((V)(40D))), "map", ref _mc3057[343], Fn((V _arrowThis3065, int _argc3058, V x_3064, V _a3061, V _a3062, V _a3063, V[] _rest3059) => {
return Call(cyl_14, V.Undef, x_3064, ((V)(132D)), ((V)(0D)), ((V)(0.5)), ((V)(22D)), ((V)("#9aa3a8")), Lit(ref _sh[508], _ln[508], ((V)(4D))));
}, 1, "", true))).Add(Call(arcW_18, V.Undef, ((V)(0D)), ((V)(128D)), ((V)(0D)), ((V)(62D)), ((V)(50D)), ((V)(3D)), ((V)(3D)), ((V)(0D)), ((V)((2D * PI_32))), ((V)("#23252e")), Call(mt_35, V.Undef, Lit(ref _sh[509], _ln[509], ((V)(28D)))))).Add(Call(arcW_18, V.Undef, ((V)(0D)), ((V)(110D)), ((V)(0D)), ((V)(46D)), ((V)(37D)), ((V)(3D)), ((V)(3D)), ((V)(0D)), ((V)((2D * PI_32))), ((V)("#23252e")), Call(mt_35, V.Undef, Lit(ref _sh[510], _ln[510], ((V)(24D)))))).Add(Call(arcW_18, V.Undef, ((V)(0D)), ((V)(94D)), ((V)(0D)), ((V)(30D)), ((V)(24D)), ((V)(3D)), ((V)(3D)), ((V)(0D)), ((V)((2D * PI_32))), ((V)("#23252e")), Call(mt_35, V.Undef, Lit(ref _sh[511], _ln[511], ((V)(20D)))))).Add(Call(cyl_14, V.Undef, ((V)(0D)), ((V)(146D)), ((V)(0D)), ((V)(6D)), ((V)(8D)), ((V)("#2c2d31")), Call(mt_35, V.Undef, Lit(ref _sh[512], _ln[512], ((V)(10D)))))).V);
if (GeN(lv_2915, 5D)) {
PushC(o_3020, ref _mc3057[344], Call(slab_16, V.Undef, ((V)(0D)), ((V)(14D)), ((V)((-52D))), ((V)(150D)), ((V)(96D)), ((V)(4D)), ((V)("#14151c")), Call(mt_35, V.Undef, Lit(ref _sh[513], _ln[513], ((V)(4D))))));
}
return o_3020;
return default;
}, 1, "", true);
return Lit(ref _sh[515], _ln[515], ((V)(176D)), ((V)((GeN(lv_2915, 5D) ? 120D : 60D))), rig_2920, Fn((V _arrowThis3073, int _argc3066, V c_3072, V _a3069, V _a3070, V _a3071, V[] _rest3067) => {
MC[] _mc3105 = _mc;
IC[] _ic3132 = _ic;
JsStrBuf f_3074 = null;
V rings_3075 = default;
V fl_3076 = default;
f_3074 = new JsStrBuf("");
if (GeN(lv_2915, 5D)) {
f_3074.V(Call(grid_2919, V.Undef, c_3072, ((V)((-49.6))), ((V)(106D)), ((V)(9.8)), ((V)(10.8)), ((V)(14D)), ((V)(8D))));
}
rings_3075 = Arr(Arr(((V)(131D)), ((V)(62D)), ((V)(50D))), Arr(((V)(113D)), ((V)(46D)), ((V)(37D))), Arr(((V)(97D)), ((V)(30D)), ((V)(24D))));
InvokeC(rings_3075, "forEach", ref _mc3105[348], Fn((V _arrowThis3091, int _argc3077, V _a3079, V i_3083, V _a3081, V _a3082, V[] _rest3078) => {
MC[] _mc3104 = _mc;
V y_3086 = default;
V a_3088 = default;
V b_3090 = default;
{ V _t3084 = ListOf(_a3079);
{ V _t3085 = GetIdx(_t3084, 0D);
y_3086 = _t3085; }
{ V _t3087 = GetIdx(_t3084, 1D);
a_3088 = _t3087; }
{ V _t3089 = GetIdx(_t3084, 2D);
b_3090 = _t3089; }
}
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc3104[347], Fn((V _arrowThis3099, int _argc3092, V k2_3098, V _a3095, V _a3096, V _a3097, V[] _rest3093) => {
MC[] _mc3102 = _mc;
IC[] _ic3103 = _ic;
V a0_3100 = default;
V e_3101 = default;
a0_3100 = InvokeC(c_3072, "p", ref _mc3102[345], ((V)((((-ToNum(a_3088)) * 0.5) + ((ToNum(k2_3098) * ToNum(a_3088)) * 0.5)))), y_3086, ((V)(0D)));
e_3101 = InvokeC(c_3072, "p", ref _mc3102[346], ((V)(((((-ToNum(a_3088)) * 0.5) + ((ToNum(k2_3098) * ToNum(a_3088)) * 0.5)) * 2.4))), ((V)(0D)), ((V)(30D)));
f_3074.S("<path d=\"M").V(Call(P2_39, V.Undef, a0_3100)).S("L").V(Call(f1_23, V.Undef, ((V)((ToNum(GetI(e_3101, 0)) - (14D * ToNum(GetC(c_3072, "k", ref _ic3103[231])))))))).S(" ").V(Call(f1_23, V.Undef, GetI(e_3101, 1))).S("L").V(Call(f1_23, V.Undef, Add(GetI(e_3101, 0), ((V)((14D * ToNum(GetC(c_3072, "k", ref _ic3103[232])))))))).S(" ").V(Call(f1_23, V.Undef, GetI(e_3101, 1))).S("Z\" fill=\"").V(GetIdx(pal_2913, (ToNum(Add(i_3083, k2_3098)) % ToNum(GetLen(pal_2913))))).S("\" opacity=\"0.12\">").V(Call(an_37, V.Undef, ((V)("fill")), vals_2916, ((V)(3D)), ((V)(((-ToNum(Add(i_3083, k2_3098))) * 0.4))))).V(Call(an_37, V.Undef, ((V)("opacity")), ((V)((SEqS(mode_2914, "Pulse") ? "0.25;0.02;0.25" : "0.05;0.22;0.05"))), ((V)((SEqS(mode_2914, "Pulse") ? 1.1 : 2.4))), ((V)(((-ToNum(Add(((V)((ToNum(i_3083) * 3D))), k2_3098))) * 0.3))))).S("</path>");
return default;
}, 1, "", true));
return default;
}, 2, "", true));
InvokeC(rings_3075, "forEach", ref _mc3105[349], Fn((V _arrowThis3120, int _argc3106, V _a3108, V i_3112, V _a3110, V _a3111, V[] _rest3107) => {
IC[] _ic3121 = _ic;
V y_3115 = default;
V a_3117 = default;
V b_3119 = default;
{ V _t3113 = ListOf(_a3108);
{ V _t3114 = GetIdx(_t3113, 0D);
y_3115 = _t3114; }
{ V _t3116 = GetIdx(_t3113, 1D);
a_3117 = _t3116; }
{ V _t3118 = GetIdx(_t3113, 2D);
b_3119 = _t3118; }
}
f_3074.S("<g transform=\"").V(Call(planeH_45, V.Undef, GetC(c_3072, "p", ref _ic3121[233]), Add(y_3115, ((V)(3D))))).S("\"><ellipse rx=\"").V(a_3117).S("\" ry=\"").V(b_3119).S("\" fill=\"none\" stroke-width=\"2.2\" stroke=\"").V(GetIdx(pal_2913, (ToNum(i_3112) % ToNum(GetLen(pal_2913))))).S("\"").S((SEqS(mode_2914, "Chase") ? " stroke-dasharray=\"10 6\"" : "")).S(" filter=\"url(#gw)\">").V(Call(sa_2918, V.Undef, i_3112)).V((SEqS(mode_2914, "Chase") ? Call(an_37, V.Undef, ((V)("stroke-dashoffset")), ((V)(string.Concat("0;", (NumTruthy((ToNum(i_3112) % 2D)) ? "-" : ""), "64"))), ((V)(2D))) : ((V)("")))).S("</ellipse></g>");
return default;
}, 2, "", true));
if (GeN(lv_2915, 5D)) {
V h_3122 = default;
h_3122 = InvokeC(c_3072, "p", ref _mc3105[350], ((V)(0D)), ((V)(146D)), ((V)(0D)));
f_3074.V(InvokeC(Call(rep_36, V.Undef, ((V)(5D)), Fn((V _arrowThis3130, int _argc3123, V i_3129, V _a3126, V _a3127, V _a3128, V[] _rest3124) => {
IC[] _ic3131 = _ic;
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(P2_39, V.Undef, h_3122)).S(")\"><g>").V(Call(at_38, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N(((-30D) + (ToNum(i_3129) * 6D))).S(";").N((30D - (ToNum(i_3129) * 6D))).S(";").N(((-30D) + (ToNum(i_3129) * 6D))).End())), ((V)((3D + (ToNum(i_3129) * 0.4)))))).S("<path d=\"M0 0L").V(Call(f1_23, V.Undef, ((V)((((ToNum(i_3129) - 2D) * 20D) * ToNum(GetC(c_3072, "k", ref _ic3131[234]))))))).S(" ").V(Call(f1_23, V.Undef, ((V)((150D * ToNum(GetC(c_3072, "k", ref _ic3131[235]))))))).S("\" stroke=\"").V(GetIdx(pal_2913, (ToNum(i_3129) % ToNum(GetLen(pal_2913))))).S("\" stroke-width=\"0.9\" opacity=\"0.85\" filter=\"url(#gw)\">").V(Call(sa_2918, V.Undef, i_3129)).S("</path></g></g>").End()));
}, 1, "", true)), "join", ref _mc3105[351], ((V)(""))));
}
fl_3076 = InvokeC(c_3072, "p", ref _mc3105[352], ((V)(0D)), ((V)(0D)), ((V)(30D)));
f_3074.S("<ellipse cx=\"").V(Call(f1_23, V.Undef, GetI(fl_3076, 0))).S("\" cy=\"").V(Call(f1_23, V.Undef, GetI(fl_3076, 1))).S("\" rx=\"").V(Call(f1_23, V.Undef, ((V)((70D * ToNum(GetC(c_3072, "k", ref _ic3132[236]))))))).S("\" ry=\"").V(Call(f1_23, V.Undef, ((V)((((70D * ToNum(GetC(c_3072, "k", ref _ic3132[237]))) * ToNum(GetC(X_9, "SA", ref _ic3132[238]))) * 0.6))))).S("\" fill=\"").V(GetI(pal_2913, 0)).S("\" opacity=\"0.18\">").V(Call(an_37, V.Undef, ((V)("fill")), vals_2916, ((V)(3D)))).S("</ellipse>");
return Lit(ref _sh[514], _ln[514], GLOW_48, ((V)(f_3074.Str)));
return default;
}, 1, "fx", true));
return default;
}, 1, "", true), ref _ic245[239]);
LUXC_60 = Arr(Lit(ref _sh[516], _ln[516], ((V)("Emerald Velvet")), ((V)("#1f6a4c"))), Lit(ref _sh[517], _ln[517], ((V)("Sapphire Velvet")), ((V)("#2b3f7a"))), Lit(ref _sh[518], _ln[518], ((V)("Burgundy Velvet")), ((V)("#7f2030"))), Lit(ref _sh[519], _ln[519], ((V)("Plum Velvet")), ((V)("#5a2a5e"))), Lit(ref _sh[520], _ln[520], ((V)("Mustard Velvet")), ((V)("#c99a2e"))), Lit(ref _sh[521], _ln[521], ((V)("Ivory Boucl\u00e9")), ((V)("#ece5d6"))), Lit(ref _sh[522], _ln[522], ((V)("Charcoal Linen")), ((V)("#4a4a4f"))));
LROT_61 = Fn((V _arrowThis3140, int _argc3133, V i_3139, V _a3136, V _a3137, V _a3138, V[] _rest3134) => {
MC[] _mc3141 = _mc;
return InvokeC(InvokeC(LUXC_60, "slice", ref _mc3141[354], i_3139), "concat", ref _mc3141[355], InvokeC(LUXC_60, "slice", ref _mc3141[353], ((V)(0D)), i_3139));
}, 1, "", true);
POUF_62 = Arr(Lit(ref _sh[523], _ln[523], ((V)("Macram\u00e9 Cream")), ((V)("#efe6d4"))), Lit(ref _sh[524], _ln[524], ((V)("Emerald Velvet")), ((V)("#1f6a4c"))), Lit(ref _sh[525], _ln[525], ((V)("Cognac Leather")), ((V)("#a8592b"))), Lit(ref _sh[526], _ln[526], ((V)("Cloud Lavender")), ((V)("#b9a6e0"))), Lit(ref _sh[527], _ln[527], ((V)("Mustard Knit")), ((V)("#d8a531"))), Lit(ref _sh[528], _ln[528], ((V)("Navy Velvet")), ((V)("#2f4870"))));
QUOTES_63 = Arr(((V)("Home Sweet Home")), ((V)("Living Room")), ((V)("Kitchen")), ((V)("Bedroom")), ((V)("Bath Time")), ((V)("Welcome Home")), ((V)("Squish Squad")), ((V)("Family")), ((V)("Good Vibes")));
SIGNTX_64 = Arr(((V)("DANCE!")), ((V)("Party Time")), ((V)("Good Vibes")), ((V)("Squish Squad")), ((V)("VIP")), ((V)("Disco Night")), ((V)("Turn It Up")));
DEL_65 = New(GV("Set", ref _ic245[240]), Arr(((V)("LIV-014")), ((V)("LIV-017")), ((V)("LIV-053")), ((V)("LIV-073")), ((V)("LIV-093")), ((V)("KIT-020")), ((V)("KIT-040")), ((V)("KIT-060")), ((V)("KIT-080")), ((V)("KIT-100")), ((V)("KIT-088")), ((V)("MOV-012")), ((V)("MOV-032")), ((V)("MOV-052")), ((V)("MOV-072")), ((V)("MOV-092")), ((V)("CLB-012")), ((V)("CLB-032")), ((V)("CLB-052")), ((V)("CLB-072")), ((V)("CLB-092")), ((V)("BTH-012")), ((V)("BTH-032")), ((V)("BTH-052")), ((V)("BTH-072")), ((V)("BTH-092"))));
SET_66 = NewObj(65).Put("LIV-004", Lit(ref _sh[529], _ln[529], ((V)("Tacked-Up Wall Calendar (Live Date Tracker)")), ((V)("calendar")), ((V)("cal")), ((V)("Always shows today. Tap days to mark them; past days get crossed off.")))).Put("LIV-084", Lit(ref _sh[530], _ln[530], ((V)("masterpiece")), ((V)("paint")), PAINT_56, ((V)("A living painting: it moves on its own. Tap it to repaint.")))).Put("LIV-033", Lit(ref _sh[531], _ln[531], ((V)("Cloud Puff Pouf")), ((V)("puffPouf")), ((V)("squish")), POUF_62, ((V)("One pouf in any colour (replaces the Macram\u00e9 Pouf, Velvet Ottoman, Moroccan Footstool and Levitating Foot Cloud). Squishes when a creature sits or when poked.")))).Put("MOV-013", Lit(ref _sh[532], _ln[532], ((V)("futon")))).Put("LIV-055", Lit(ref _sh[533], _ln[533], ((V)("hearth@cot")))).Put("LIV-075", Lit(ref _sh[534], _ln[534], ((V)("hearth@mod")))).Put("LIV-006", Lit(ref _sh[536], _ln[536], ((V)("rsofa")), Lit(ref _sh[535], _ln[535], ((V)(2D))))).Put("LIV-026", Lit(ref _sh[538], _ln[538], ((V)("rsofa")), Lit(ref _sh[537], _ln[537], ((V)(3D))))).Put("LIV-046", Lit(ref _sh[540], _ln[540], ((V)("rsofa")), Lit(ref _sh[539], _ln[539], ((V)(4D)), ((V)("L"))))).Put("LIV-066", Lit(ref _sh[542], _ln[542], ((V)("rsofa")), Lit(ref _sh[541], _ln[541], ((V)(5D)), ((V)("pit"))))).Put("LIV-086", Lit(ref _sh[544], _ln[544], ((V)("rsofa")), Lit(ref _sh[543], _ln[543], ((V)(3D)), ((V)(1D))))).Put("LIV-010", Lit(ref _sh[545], _ln[545], ((V)("rchair")))).Put("LIV-030", Lit(ref _sh[547], _ln[547], ((V)("rsofa")), Lit(ref _sh[546], _ln[546], ((V)(1D))))).Put("LIV-050", Lit(ref _sh[549], _ln[549], ((V)("rchair")), Lit(ref _sh[548], _ln[548], ((V)("papasan"))))).Put("LIV-070", Lit(ref _sh[551], _ln[551], ((V)("rsofa")), Lit(ref _sh[550], _ln[550], ((V)(1D))))).Put("LIV-090", Lit(ref _sh[553], _ln[553], ((V)("rsofa")), Lit(ref _sh[552], _ln[552], ((V)(1D)), ((V)(1D))))).Put("KIT-007", Lit(ref _sh[554], _ln[554], ((V)("dripCoffee")))).Put("KIT-027", Lit(ref _sh[555], _ln[555], ((V)("podBrewer")))).Put("KIT-011", Lit(ref _sh[556], _ln[556], ((V)("toaster")), ((V)("toast")), ((V)("Tap to pop bread in; it pops up toasted after 5 seconds.")))).Put("KIT-006", Lit(ref _sh[557], _ln[557], ((V)("dish2")), ((V)("dish")))).Put("KIT-026", Lit(ref _sh[558], _ln[558], ((V)("dish2")), ((V)("dish")))).Put("KIT-046", Lit(ref _sh[559], _ln[559], ((V)("dish2")), ((V)("dish")))).Put("KIT-066", Lit(ref _sh[560], _ln[560], ((V)("dish2")), ((V)("dish")))).Put("KIT-086", Lit(ref _sh[561], _ln[561], ((V)("dish2")), ((V)("dish")))).Put("KIT-031", Lit(ref _sh[562], _ln[562], ((V)("standMixer")), PASTEL_57)).Put("KIT-047", Lit(ref _sh[563], _ln[563], ((V)("espresso")))).Put("KIT-087", Lit(ref _sh[564], _ln[564], ((V)("sommelier")))).Put("KIT-091", Lit(ref _sh[565], _ln[565], ((V)("synth")))).Put("KIT-015", Lit(ref _sh[566], _ln[566], ((V)(1D)))).Put("KIT-035", Lit(ref _sh[567], _ln[567], ((V)(2D)))).Put("KIT-055", Lit(ref _sh[568], _ln[568], ((V)(3D)))).Put("KIT-075", Lit(ref _sh[569], _ln[569], ((V)(4D)))).Put("KIT-095", Lit(ref _sh[570], _ln[570], ((V)(5D)))).Put("KIT-028", Lit(ref _sh[571], _ln[571], ((V)("Wire Fruit Basket & Glass Cookie Jar")), ((V)("fruitJar")))).Put("KIT-068", Lit(ref _sh[572], _ln[572], ((V)("Glass Cloche Cookie Jar with Choc-Chip Cookies")), ((V)("cookieJar")))).Put("KIT-019", Lit(ref _sh[573], _ln[573], ((V)("barstool")))).Put("KIT-039", Lit(ref _sh[574], _ln[574], ((V)("barstool")))).Put("KIT-059", Lit(ref _sh[575], _ln[575], ((V)("barstool")))).Put("KIT-079", Lit(ref _sh[576], _ln[576], ((V)("barstool")))).Put("KIT-099", Lit(ref _sh[577], _ln[577], ((V)("barstool")))).Put("KIT-036", Lit(ref _sh[578], _ln[578], ((V)("rchair")))).Put("KIT-056", Lit(ref _sh[579], _ln[579], ((V)("rchair")))).Put("KIT-076", Lit(ref _sh[580], _ln[580], ((V)("rchair")))).Put("KIT-096", Lit(ref _sh[581], _ln[581], ((V)("podSeat")))).Put("KIT-082", Lit(ref _sh[583], _ln[583], ((V)("Ultrasonic Wave-Clean Basin in a Royal Calacatta L-Kitchen")), ((V)("luxCounter")), Lit(ref _sh[582], _ln[582], ((V)("L")), ((V)(1D))))).Put("KIT-090", Lit(ref _sh[585], _ln[585], ((V)("Self-Healing Obsidian U-Kitchen with Motorized Lift Cabinets")), ((V)("luxCounter")), Lit(ref _sh[584], _ln[584], ((V)("U")), ((V)(1D))))).Put("KIT-093", Lit(ref _sh[587], _ln[587], ((V)("Gilded Teppanyaki & Smart-Scale Chef's Island")), ((V)("luxCounter")), Lit(ref _sh[586], _ln[586], ((V)("I")), ((V)(1D))))).Put("KIT-073", Lit(ref _sh[589], _ln[589], ((V)("luxCounter")), Lit(ref _sh[588], _ln[588], ((V)("I")), ((V)(1D))))).Put("KIT-083", Lit(ref _sh[590], _ln[590], ((V)("robotCart")), ((V)("Rolls back and forth delivering plates.")))).Put("YRD-004", Lit(ref _sh[591], _ln[591], ((V)("Junkyard Charm: Flamingo & Garden Gnome")))).Put("YRD-024", Lit(ref _sh[592], _ln[592], ((V)("Cottage Garden: Copper Wind Chime & Birdhouse")))).Put("YRD-044", Lit(ref _sh[593], _ln[593], ((V)("Tuscan Terrace: Stone Sundial & Tiered Birdbath")))).Put("YRD-064", Lit(ref _sh[594], _ln[594], ((V)("Zen Temple Garden: Limestone Buddha & Pagoda Lanterns")))).Put("YRD-084", Lit(ref _sh[595], _ln[595], ((V)("Sky Garden: Levitating Mirror-Chrome Wind Sculpture")))).Put("YRD-008", Lit(ref _sh[596], _ln[596], ((V)("Junkyard Charm: Rusty Watering Can & Tin Candle")))).Put("YRD-028", Lit(ref _sh[597], _ln[597], ((V)("Cottage Garden: Galvanized Drinks Tub & Gingham Napkins")))).Put("YRD-048", Lit(ref _sh[598], _ln[598], ((V)("Tuscan Terrace: Terracotta Torch & Hurricane Lantern")))).Put("YRD-068", Lit(ref _sh[599], _ln[599], ((V)("Zen Temple Garden: Brass Ice Bucket & Bonsai Shears")))).Put("YRD-088", Lit(ref _sh[600], _ln[600], ((V)("Sky Garden: Holo Star-Map Globe & Floating Carafe")))).Put("YRD-061", Lit(ref _sh[601], _ln[601], ((V)("Ivy-Covered Limestone Garden Wall with Wrought-Iron Railing")))).Put("YRD-003", Lit(ref _sh[602], _ln[602], ((V)("Single Bug-Zapper Bulb on a Post")))).Put("YRD-020", Lit(ref _sh[603], _ln[603], ((V)("Muddy Coir Bristle Patio Mat")))).Put("BED-072", Lit(ref _sh[604], _ln[604], ((V)("Floor-to-Ceiling French Windows with Juliet Balcony")))).Put("BED-011", Lit(ref _sh[605], _ln[605], ((V)("Narrow Plastic-Frame Wall Mirror")))).Put("BTH-003", Lit(ref _sh[606], _ln[606], ((V)("Loose Metal Wall Hook")))).V;
Q_67 = Lit(ref _sh[607], _ln[607], QUOTES_63, ((V)("text")));
SG_68 = Fn((V _arrowThis3149, int _argc3142, V st_3148, V _a3145, V _a3146, V _a3147, V[] _rest3143) => {
return Lit(ref _sh[609], _ln[609], Lit(ref _sh[608], _ln[608], st_3148), SIGNTX_64, ((V)("text")));
}, 1, "", true);
LED_69 = Fn((V _arrowThis3157, int _argc3150, V lv_3156, V _a3153, V _a3154, V _a3155, V[] _rest3151) => {
return Lit(ref _sh[611], _ln[611], Lit(ref _sh[610], _ln[610], lv_3156), PALS_58, MODES_59);
}, 1, "", true);
SetC(N_24, "abcBlocks", Fn((V _arrowThis3165, int _argc3158, V S_3164, V _a3161, V _a3162, V _a3163, V[] _rest3159) => {
IC[] _ic3169 = _ic;
V k_3166 = default;
V cs_3167 = default;
V o_3168 = default;
k_3166 = GetC(S_3164, "k", ref _ic3169[241]);
cs_3167 = (SEqS(k_3166, "candy") ? Arr(GetI(NE_27, 0), GetI(NE_27, 2), GetI(NE_27, 4), GetI(NE_27, 1)) : (SEqS(k_3166, "royal") ? Arr(((V)("#f4f1ea")), GOLD_28, ((V)("#7a1e2c")), ((V)("#f4f1ea"))) : (SEqS(k_3166, "junk") ? Arr(((V)("#c9a36a")), ((V)("#9fb7a0")), ((V)("#d6b65a")), ((V)("#b88a5a"))) : Arr(((V)("#7cc4e8")), ((V)("#8fd3a8")), ((V)("#f6d466")), ((V)("#f29a8a"))))));
o_3168 = Lit(ref _sh[612], _ln[612], ((V)(4D)), ((V)(2D)), ((V)("paint")));
return Lit(ref _sh[617], _ln[617], ((V)(80D)), ((V)(54D)), ((V)("play")), Lit(ref _sh[613], _ln[613], ((V)(56D)), ((V)(14D))), Fn((V _arrowThis3176, int _argc3170, V _a3172, V _a3173, V _a3174, V _a3175, V[] _rest3171) => {
return Arr(Call(box_12, V.Undef, ((V)((-18D))), ((V)(0D)), ((V)(0D)), ((V)(30D)), ((V)(30D)), ((V)(30D)), GetI(cs_3167, 0), o_3168), Call(box_12, V.Undef, ((V)(16D)), ((V)(0D)), ((V)(6D)), ((V)(30D)), ((V)(30D)), ((V)(30D)), GetI(cs_3167, 1), Object_assign(Lit(ref _sh[614], _ln[614], ((V)(0.3))), o_3168)), Call(box_12, V.Undef, ((V)((-2D))), ((V)(30D)), ((V)(2D)), ((V)(30D)), ((V)(30D)), ((V)(30D)), GetI(cs_3167, 2), Object_assign(Lit(ref _sh[615], _ln[615], ((V)((-0.25)))), o_3168)), Call(box_12, V.Undef, ((V)(30D)), ((V)(0D)), ((V)((-16D))), ((V)(16D)), ((V)(16D)), ((V)(16D)), GetI(cs_3167, 3), Lit(ref _sh[616], _ln[616], ((V)(3D)), ((V)(1.5)), ((V)(0.6)), ((V)("paint")))));
}, 0, "build", true));
return default;
}, 1, "", true), ref _ic245[242]);
ADD_70 = Arr(Arr(((V)("LIV")), ((V)(101D)), ((V)(1D)), ((V)(19D)), ((V)(21D)), ((V)("Wall Quote")), ((V)("Hand-Lettered Paper Banner Quote")), ((V)("quote")), Q_67), Arr(((V)("LIV")), ((V)(102D)), ((V)(2D)), ((V)(19D)), ((V)(21D)), ((V)("Wall Quote")), ((V)("Painted Driftwood Plank Quote Sign")), ((V)("quote")), Q_67), Arr(((V)("LIV")), ((V)(103D)), ((V)(3D)), ((V)(19D)), ((V)(21D)), ((V)("Wall Quote")), ((V)("Script Vinyl Wall Quote Decal")), ((V)("quote")), Q_67), Arr(((V)("LIV")), ((V)(104D)), ((V)(4D)), ((V)(19D)), ((V)(21D)), ((V)("Wall Quote")), ((V)("Brass Wire Script Wall Quote")), ((V)("quote")), Q_67), Arr(((V)("LIV")), ((V)(105D)), ((V)(5D)), ((V)(19D)), ((V)(21D)), ((V)("Wall Quote")), ((V)("Glowing Neon Script Wall Quote")), ((V)("quote")), Q_67), Arr(((V)("LIV")), ((V)(106D)), ((V)(5D)), ((V)(2D)), ((V)(2D)), ((V)("Floor Surface")), ((V)("Mirror-Polished Calacatta Gold Marble Floor")), ((V)("s:floor")), Lit(ref _sh[618], _ln[618], ((V)("Pristine showroom marble with gold inlay and a moving shine.")))), Arr(((V)("KIT")), ((V)(101D)), ((V)(2D)), ((V)(19D)), ((V)(21D)), ((V)("Wall Quote")), ((V)("Painted Wooden 'Kitchen' Sign")), ((V)("quote")), Object_assign(Lit(ref _sh[619], _ln[619], ((V)("Kitchen"))), Q_67)), Arr(((V)("KIT")), ((V)(102D)), ((V)(3D)), ((V)(10D)), ((V)(22D)), ((V)("Dining Table")), ((V)("Solid Oak & Carrara Marble 4-Seat Round Dining Table")), ((V)("diningTable")), Lit(ref _sh[621], _ln[621], ((V)("Table only - fits 4 dining chairs (sold separately).")), Lit(ref _sh[620], _ln[620], ((V)(4D)), ((V)(1D)), ((V)("#c8925a")), ((V)("#f4f1ec")), ((V)("#c9c1b5"))))), Arr(((V)("KIT")), ((V)(103D)), ((V)(4D)), ((V)(10D)), ((V)(22D)), ((V)("Dining Table")), ((V)("Walnut Trestle & Calacatta Marble 6-Seat Dining Table")), ((V)("diningTable")), Lit(ref _sh[623], _ln[623], ((V)("Table only - fits 6 dining chairs (sold separately).")), Lit(ref _sh[622], _ln[622], ((V)(6D)), ((V)("#6b4226")), ((V)("#f2efea")), ((V)("#c9b98a"))))), Arr(((V)("KIT")), ((V)(104D)), ((V)(5D)), ((V)(10D)), ((V)(22D)), ((V)("Dining Table")), ((V)("Royal Ebony & Gold-Veined Nero Marble 8-Seat Banquet Table")), ((V)("diningTable")), Lit(ref _sh[625], _ln[625], ((V)("Table only - fits 8 dining chairs (sold separately).")), Lit(ref _sh[624], _ln[624], ((V)(8D)), ((V)("#2c2420")), ((V)("#26232b")), GOLD_28, ((V)(1D))))), Arr(((V)("KIT")), ((V)(105D)), ((V)(3D)), ((V)(11D)), ((V)(11D)), ((V)("Dining Chair")), ((V)("Walnut & Linen Button-Tufted Dining Chair")), ((V)("luxDChair")), Lit(ref _sh[627], _ln[627], LUXC_60, Lit(ref _sh[626], _ln[626], ((V)("#6b4226"))))), Arr(((V)("KIT")), ((V)(106D)), ((V)(4D)), ((V)(11D)), ((V)(11D)), ((V)("Dining Chair")), ((V)("Brushed Brass & Velvet Channel-Back Dining Chair")), ((V)("luxDChair")), Lit(ref _sh[629], _ln[629], LUXC_60, Lit(ref _sh[628], _ln[628], ((V)(1D)), ((V)("chan"))))), Arr(((V)("KIT")), ((V)(107D)), ((V)(5D)), ((V)(11D)), ((V)(11D)), ((V)("Dining Chair")), ((V)("Royal Ebony & Gold-Leaf Tufted Velvet Dining Chair")), ((V)("luxDChair")), Lit(ref _sh[631], _ln[631], Call(LROT_61, V.Undef, ((V)(2D))), Lit(ref _sh[630], _ln[630], ((V)(1D)), ((V)("#2c2420"))))), Arr(((V)("LIV")), ((V)(107D)), ((V)(3D)), ((V)(8D)), ((V)(8D)), ((V)("Primary Couch")), ((V)("Tufted Velvet Chesterfield Sofa on Walnut Feet")), ((V)("luxSofa")), Lit(ref _sh[633], _ln[633], LUXC_60, Lit(ref _sh[632], _ln[632], ((V)(3D)), ((V)("#4a2c1a"))))), Arr(((V)("LIV")), ((V)(108D)), ((V)(4D)), ((V)(8D)), ((V)(8D)), ((V)("Primary Couch")), ((V)("Cognac Leather Chesterfield with Brass Nailheads")), ((V)("luxSofa")), Lit(ref _sh[639], _ln[639], Arr(Lit(ref _sh[634], _ln[634], ((V)("Cognac")), ((V)("#a8592b"))), Lit(ref _sh[635], _ln[635], ((V)("Oxblood")), ((V)("#6e2a24"))), Lit(ref _sh[636], _ln[636], ((V)("Espresso")), ((V)("#4a3226"))), Lit(ref _sh[637], _ln[637], ((V)("Forest")), ((V)("#2f4a36")))), Lit(ref _sh[638], _ln[638], ((V)(3D)), ((V)(1D)), ((V)("#3a2416"))))), Arr(((V)("LIV")), ((V)(109D)), ((V)(4D)), ((V)(8D)), ((V)(8D)), ((V)("Primary Couch")), ((V)("Ivory Boucl\u00e9 Channel-Tufted Sofa on a Calacatta Marble Plinth")), ((V)("luxSofa")), Lit(ref _sh[641], _ln[641], Call(LROT_61, V.Undef, ((V)(5D))), Lit(ref _sh[640], _ln[640], ((V)(3D)), ((V)("chan")), ((V)("#f2efea")), ((V)("#c9a35a"))))), Arr(((V)("LIV")), ((V)(110D)), ((V)(5D)), ((V)(8D)), ((V)(8D)), ((V)("Primary Couch")), ((V)("Royal Velvet & Gold-Leaf Grand Chesterfield")), ((V)("luxSofa")), Lit(ref _sh[643], _ln[643], Call(LROT_61, V.Undef, ((V)(2D))), Lit(ref _sh[642], _ln[642], ((V)(4D)), ((V)(1D))))), Arr(((V)("YRD")), ((V)(101D)), ((V)(1D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Chalk Hopscotch Court")), ((V)("hopscotch")), NewObj(0).V), Arr(((V)("YRD")), ((V)(102D)), ((V)(2D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Driveway Basketball Hoop")), ((V)("hoop")), NewObj(0).V), Arr(((V)("YRD")), ((V)(103D)), ((V)(3D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Tetherball Pole")), ((V)("tether")), NewObj(0).V), Arr(((V)("YRD")), ((V)(104D)), ((V)(4D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Backyard Soccer Goal")), ((V)("goal")), NewObj(0).V), Arr(((V)("YRD")), ((V)(105D)), ((V)(5D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Climbing Dome Jungle Gym")), ((V)("dome")), NewObj(0).V), Arr(((V)("YRD")), ((V)(120D)), ((V)(1D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Patched Hand-Me-Down Trampoline")), ((V)("tramp")), NewObj(0).V), Arr(((V)("YRD")), ((V)(121D)), ((V)(3D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Round Sport Trampoline with Safety Pad")), ((V)("tramp")), NewObj(0).V), Arr(((V)("YRD")), ((V)(122D)), ((V)(5D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Jelly Bounce Trampoline")), ((V)("tramp")), NewObj(0).V), Arr(((V)("YRD")), ((V)(123D)), ((V)(2D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Wooden Playground Slide")), ((V)("slide")), NewObj(0).V), Arr(((V)("YRD")), ((V)(124D)), ((V)(4D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Gilded Garden Slide")), ((V)("slide")), NewObj(0).V), Arr(((V)("YRD")), ((V)(125D)), ((V)(5D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Rainbow Wave Slide")), ((V)("slide")), NewObj(0).V), Arr(((V)("YRD")), ((V)(126D)), ((V)(4D)), ((V)(17D)), ((V)(21D)), ((V)("Backyard Games")), ((V)("Gilded Driveway Basketball Hoop")), ((V)("hoop")), NewObj(0).V), Arr(((V)("BED")), ((V)(120D)), ((V)(1D)), ((V)(16D)), ((V)(22D)), ((V)("Toys & Play")), ((V)("Wooden ABC Block Set")), ((V)("abcBlocks")), NewObj(0).V), Arr(((V)("LIV")), ((V)(120D)), ((V)(2D)), ((V)(16D)), ((V)(22D)), ((V)("Toys & Play")), ((V)("Chunky ABC Building Blocks")), ((V)("abcBlocks")), NewObj(0).V), Arr(((V)("CLB")), ((V)(101D)), ((V)(2D)), ((V)(8D)), ((V)(21D)), ((V)("LED Light Design")), ((V)("Colour-Picker LED Strip Cove Kit")), ((V)("ledRig")), Call(LED_69, V.Undef, ((V)(2D)))), Arr(((V)("CLB")), ((V)(102D)), ((V)(3D)), ((V)(8D)), ((V)(21D)), ((V)("LED Light Design")), ((V)("Layered LED Pixel Wall with Custom Patterns")), ((V)("ledRig")), Call(LED_69, V.Undef, ((V)(3D)))), Arr(((V)("CLB")), ((V)(103D)), ((V)(4D)), ((V)(8D)), ((V)(21D)), ((V)("LED Light Design")), ((V)("Tri-Layer Halo Ring & Beam Light Rig")), ((V)("ledRig")), Call(LED_69, V.Undef, ((V)(4D)))), Arr(((V)("CLB")), ((V)(104D)), ((V)(5D)), ((V)(8D)), ((V)(21D)), ((V)("LED Light Design")), ((V)("Multi-Layer Laser, Halo & Pixel Light Show")), ((V)("ledRig")), Call(LED_69, V.Undef, ((V)(5D)))), Arr(((V)("CLB")), ((V)(105D)), ((V)(1D)), ((V)(19D)), ((V)(22D)), ((V)("Wall Sign")), ((V)("Handwritten Cardboard Sign Taped to the Wall")), ((V)("rsign")), Call(SG_68, V.Undef, ((V)("card")))), Arr(((V)("CLB")), ((V)(106D)), ((V)(2D)), ((V)(19D)), ((V)(22D)), ((V)("Wall Sign")), ((V)("Chalkboard Party Sign")), ((V)("rsign")), Call(SG_68, V.Undef, ((V)("chalk")))), Arr(((V)("CLB")), ((V)(107D)), ((V)(3D)), ((V)(19D)), ((V)(22D)), ((V)("Wall Sign")), ((V)("Marquee Bulb Letter Sign")), ((V)("rsign")), Call(SG_68, V.Undef, ((V)("marq")))), Arr(((V)("CLB")), ((V)(108D)), ((V)(4D)), ((V)(19D)), ((V)(22D)), ((V)("Wall Sign")), ((V)("Custom Neon Script Sign")), ((V)("rsign")), Call(SG_68, V.Undef, ((V)("neon")))), Arr(((V)("CLB")), ((V)(109D)), ((V)(4D)), ((V)(19D)), ((V)(22D)), ((V)("Wall Sign")), ((V)("Scrolling LED Ticker Sign")), ((V)("rsign")), Call(SG_68, V.Undef, ((V)("led")))), Arr(((V)("CLB")), ((V)(110D)), ((V)(5D)), ((V)(19D)), ((V)(22D)), ((V)("Wall Sign")), ((V)("Royal Gold Marquee Crest Sign")), ((V)("rsign")), Call(SG_68, V.Undef, ((V)("royal")))));
InvokeC(Object_values(M_25), "forEach", ref _mc3206[364], Fn((V _arrowThis3184, int _argc3177, V arr_3183, V _a3180, V _a3181, V _a3182, V[] _rest3178) => {
MC[] _mc3205 = _mc;
return InvokeC(arr_3183, "forEach", ref _mc3205[363], Fn((V _arrowThis3193, int _argc3185, V e_3191, V i_3192, V _a3189, V _a3190, V[] _rest3186) => {
MC[] _mc3204 = _mc;
V fix_3194 = default;
fix_3194 = Fn((V _arrowThis3202, int _argc3195, V s_3201, V _a3198, V _a3199, V _a3200, V[] _rest3196) => {
MC[] _mc3203 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(s_3201, "replace", ref _mc3203[356], NewRegExp(RX35, "^(sofa|longSofa)(?=$|[.@*+])", ""), ((V)("rsofa"))), "replace", ref _mc3203[357], NewRegExp(RX34, "^armchair(?=$|[.@*+])", ""), ((V)("rsofa.1"))), "replace", ref _mc3203[358], NewRegExp(RX33, "^lsofa(?=$|[.@*+])", ""), ((V)("rsofa.L"))), "replace", ref _mc3203[359], NewRegExp(RX32, "^usofa(?=$|[.@*+])", ""), ((V)("rsofa.U"))), "replace", ref _mc3203[360], NewRegExp(RX31, "^pit(?=$|[.@*+])", ""), ((V)("rsofa.pit"))), "replace", ref _mc3203[361], NewRegExp(RX30, "^chair(?=$|[.@*+])", ""), ((V)("rchair")));
}, 1, "", true);
if (e_3191.IsArr) {
SetK(arr_3183, i_3192, InvokeC(e_3191, "map", ref _mc3204[362], fix_3194));
} else {
SetK(arr_3183, i_3192, Call(fix_3194, V.Undef, e_3191));
}
return default;
}, 2, "", true));
}, 1, "", true));
COLW_71 = NewRegExp(RX36, "\\b(burgundy|crimson|red|cherry|mustard|yellow|orange|lavender|purple|plum|navy|blue|teal|mint|sage|green|emerald|olive|charcoal|black|white|cream|ivory|gray|grey|silver|gold|golden|pastel|cobalt|beige)\\b", "gi");
FOOD_74 = Arr(((V)("tbFruit")), ((V)("tbCake")), ((V)("tbTeapot")), ((V)("tbJar")), ((V)("tbCup")));
SetC(RD_8, "food", Fn((V _arrowThis3214, int _argc3207, V i_3213, V _a3210, V _a3211, V _a3212, V[] _rest3208) => {
MC[] _mc3215 = _mc;
return InvokeC(RD_8, "draw", ref _mc3215[365], Lit(ref _sh[644], _ln[644], ((V)(JsStrBuf.Begin().S("FOOD-").V(i_3213).End())), ((V)("snack")), ((V)(2D)), ((V)("KIT")), ((V)(0D)), GetIdx(FOOD_74, (ToNum(i_3213) % ToNum(GetLen(FOOD_74))))));
}, 1, "", true), ref _ic245[243]);
Object_assign(RD_8, Lit(ref _sh[645], _ln[645], edit_73, ((V)(1D)), PALS_58, MODES_59, PAINT_56, QUOTES_63, SIGNTX_64));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
