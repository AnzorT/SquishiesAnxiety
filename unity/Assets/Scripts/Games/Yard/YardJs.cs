// The app's own yard games, run natively: yard-games.js v6, yg-intros.js and the seven yg-*.js as webgame/build.mjs
// builds them (with webgame/patches.mjs), compiled to C# with the rig by tools/unity/rig/jsc.mjs and run in the rig's
// realm on the browser stand-in, on the rig's one clock (Creatures/NativeRig.cs). tools/unity/rig/yard-host.js is the
// page's side of this (__yard): a game opened as the app's menu page opens one, its stage read back. Unity-free
// (tools/unity/yard-test runs it with plain dotnet): the caller boots the realm (NativeRig.Ready / RigHost.Boot) and
// steps the clock.
using System;
using System.Collections.Generic;
using SquishSquad.Creatures.Js;

namespace SquishSquad.Games.Yard
{
    /// <summary>What the game's page shows that Unity draws itself (yard-host.js ui()): the top bar's words, the hint, the
    /// games' own pills and buttons, the toasts, the intro's sheet or the results card.</summary>
    public sealed class YardUi
    {
        public double W = 780, H = 360;
        public string Phase = "play";            // "intro" | "play" | "result" | "card" (an old portrait card)
        public string Title = "", Score = "", Time = "", Hint = "";
        /// <summary>A chip under the title (the crib games' tier chip: the park games' name under "Level n"), its colour.</summary>
        public string Chip = "", ChipColor = "#e8681c";
        public bool Hurry;
        /// <summary>Hearts left (ctx.hearts; shown top middle, Squishdoku's pill), -1 when the game has none; the time pill's
        /// icon (ctx.timer(text, icon): a counter's, e.g. "hoop", "goal", "hop", "bounce"; the user, 2026-12-15).</summary>
        public int Hearts = -1; public string TimeIcon = "";
        /// <summary>The game's combo (yard-host.js YardGames.combo, 2026-12-22): how many in a row now (-1: the game has none), the
        /// round's longest, the coins it has won, the last win (its number, coins and place on the stage), and the streak
        /// lengths the counter's bar runs between.</summary>
        public int ComboN = -1, ComboBest, ComboCoins, ComboId, ComboWon, ComboFrom, ComboTo; public double ComboX, ComboY;
        public sealed class Pill { public string Css, Text; public List<(string text, string color)> Spans = new List<(string, string)>(); }
        public sealed class Button { public string Label, Color, Css, Icon; }
        public sealed class Buttons { public string Css; public List<Button> List = new List<Button>(); }
        public readonly List<Pill> Pills = new List<Pill>();
        public Buttons Bar;
        public sealed class Toast { public int Id; public string Text, Color; public double X, Y; public bool Big; }
        public readonly List<Toast> Toasts = new List<Toast>();
        /// <summary>Slide & Splash's two lane arrows while you ride (yg-slide.js .ygs-btn): on the right edge or the left, the arrow's SVG.</summary>
        public readonly List<(bool right, string icon)> Pad = new List<(bool, string)>();
        public sealed class Intro { /// <summary>(Unity, 2026-12-19: the park games) the sheet's heading (null: "How to play") and a HOW TO PLAY button over PLAY (hit "howto": the pictures).</summary>
            public string Heading; public bool HowBtn;
            public List<string> How = new List<string>(); public List<(string label, bool on, string need)> Opts = new List<(string, bool, string)>(), Lens = new List<(string, bool, string)>(); public string Best = "", Color = ""; }
        public Intro IntroSheet;
        public sealed class Result { public string Title = "", Score = "", Sub = "", Coins = "";
        /// <summary>(2026-12-23, the user: "very simple to understand in terms of the amount of coins i get") what paid what, a line each
        /// ("11 hugs × 2", 22); the round's own coins, all the lines together; whether the ×2 is in.</summary>
        public readonly List<(string label, int coins)> Lines = new List<(string, int)>(); public int Own; public bool Doubled;
        public int Bonus, Best;   // (the combo's coins as the card shows them and its longest streak)
        public int Stars;   // (Stars -1: the card has no stars row: Bounce Dunk, Hoop Climb pay coins only)
        public List<string> Buttons = new List<string>();
        /// <summary>The ×2 button by the coins (watch an ad, the coins doubled; the user, 2026-12-14): 0 none, 1 offered, 2 offered
        /// but its ad still loading (dimmed), 3 used (the coins shown doubled, in green).</summary>
        public int Ad;
        static readonly System.Text.RegularExpressions.Regex Num = new System.Text.RegularExpressions.Regex("\\d+");
        /// <summary>The coins a card pays: the number in its coins line ("+12 coins (preview)": 12), 0 without one.</summary>
        public static int CoinsOf(string coins) { var m = Num.Match(coins ?? ""); return m.Success && int.TryParse(m.Value, out var n) ? n : 0; }
        /// <summary>The card as Unity shows it once paid (2026-12-14): its coins ("+12", doubled once the ×2's ad is
        /// watched) and the ×2's state (see Ad).</summary>
        /// (No stars on it either, the user, 2026-12-14: the score, the coins and the buttons, as the park games' card.)
        public void Paid(int coins, bool doubled, bool adReady, int bonus = 0) { Own = coins; Bonus = bonus; Doubled = doubled; Ad = coins + bonus <= 0 ? 0 : doubled ? 3 : adReady ? 1 : 2; Stars = -1; }
        }
        public Result Res;
        /// <summary>The card's lines out of (how many, one, many, coins each); those with none left out, the first kept if all are.</summary>
        public static List<(string, int)> Lines(params (int n, string one, string many, int each)[] kinds)
        {
            var o = new List<(string, int)>();
            foreach (var k in kinds) if (k.n > 0) o.Add(($"{k.n} {(k.n == 1 ? k.one : k.many)} × {k.each}", k.n * k.each));
            if (o.Count == 0) o.Add(($"0 {kinds[0].many} × {kinds[0].each}", 0));
            return o;
        }
    }

    public static class YardJs
    {
        static V Y => Rt.G("__yard");
        // (on the rig thread: Creatures/Js/RigThread)
        static V Call(string k) => RigThread.Run(() => { var v = Rt.Invoke(Y, k); Rt.RunMicrotasks(); return v; });
        static V Call(string k, V a) => RigThread.Run(() => { var v = Rt.Invoke(Y, k, a); Rt.RunMicrotasks(); return v; });
        static V Call(string k, V a, V b) => RigThread.Run(() => { var v = Rt.Invoke(Y, k, a, b); Rt.RunMicrotasks(); return v; });
        static V Call(string k, V a, V b, V c) => RigThread.Run(() => { var v = Rt.Invoke(Y, k, a, b, c); Rt.RunMicrotasks(); return v; });

        /// <summary>(Slide &amp; Splash's white flash waits for it: yg-slide.js unflash) something in view is still to be drawn.</summary>
        public static void Busy(bool on) => Small(() => Rt.Set(Rt.GlobalV, "__ygBusy", on ? V.True : V.False));
        // (2026-12-20: the measuring switches' calls, one a frame: handed to the rig's thread and waited for, a collection that
        //  came in between was a 144-232 ms frame of the A16 that no player has)
        static void Small(Action a) => RigThread.Here(() => { a(); return true; });
        // (small reads, made on this thread: RigThread.Here)
        static V Ask(string k) => RigThread.Here(() => { var v = Rt.Invoke(Y, k); Rt.RunMicrotasks(); return v; });
        static V Ask(string k, V a) => RigThread.Here(() => { var v = Rt.Invoke(Y, k, a); Rt.RunMicrotasks(); return v; });

        /// <summary>Whether the realm has the yard games (yard-host.js and the games compiled in).</summary>
        public static bool Available => !Rt.G("__yard").IsNullish && !Rt.G("YardGames").IsNullish;

        /// <summary>Opens the game `id` (yard-games.js's id: hoop, dunk, climb, soccer, hop, tramp, slide, corn, pong) with the creature
        /// `key` playing (as the app's menu picks it on the strip: one of the yard's sets, else the yard's own choice).</summary>
        public static bool Open(string id, string key)
        {
            // (2026-12-17) Developer mode's god mode for the page's ctx.hearts and yg-hop's own count (window.__ygGod; the
            // C# made of them reads DevTools.God itself)
            RigThread.Run(() => Rt.Set(Rt.GlobalV, "__ygGod", DevTools.God ? V.True : V.False));
            return Rt.Truthy(Call("open", id, key ?? "", CamLite));
        }
        /// <summary>(2026-12-07) Hoop Shot's walk: its yard, drawn again every frame while the camera moves, is the lighter one
        /// (yg-hoop.js drawCourt lo: YardGames.camLite, set by yard-host.js open). PerfLab camlite=0: the whole yard.</summary>
        public static bool CamLite = true;
        /// <summary>(2026-12-13) The styles of game `id` the player doesn't own (option id -> what its tap says; null: owned),
        /// before Open: the game starts with the first owned one and the intro shows the others locked. Null: all open.</summary>
        public static void Locks(string id, IDictionary<string, string> locks)
        {
            var sb = new System.Text.StringBuilder("{");
            if (locks != null && id != null)
            {
                sb.Append(Q(id)).Append(":{"); bool first = true;
                foreach (var kv in locks) { if (!first) sb.Append(','); first = false; sb.Append(Q(kv.Key)).Append(':').Append(kv.Value == null ? "null" : Q(kv.Value)); }
                sb.Append('}');
            }
            Call("locks", sb.Append('}').ToString());
        }
        /// <summary>(2026-12-13) Game `id`'s run lengths, shortest first (label, length in the game's units, null when open
        /// else what its tap says), before Open: the game starts with the longest open one, and the intro shows them as a
        /// row of their own (Slide & Splash). Null: none.</summary>
        public static void Lens(string id, IList<(string label, double len, string need)> lens)
        {
            var sb = new System.Text.StringBuilder("{");
            if (lens != null && id != null)
            {
                sb.Append(Q(id)).Append(":[");
                for (int i = 0; i < lens.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append("{\"label\":").Append(Q(lens[i].label)).Append(",\"len\":").Append(lens[i].len.ToString(System.Globalization.CultureInfo.InvariantCulture))
                      .Append(",\"lock\":").Append(lens[i].need == null ? "null" : Q(lens[i].need)).Append('}');
                }
                sb.Append(']');
            }
            Call("lens", sb.Append('}').ToString());
        }
        /// <summary>Picks run length i on the intro (an open one).</summary>
        public static void PickLen(int i) => Call("len", i);
        static string Q(string s)
        {
            var sb = new System.Text.StringBuilder("\"");
            foreach (var c in s) { if (c == '"' || c == '\\') sb.Append('\\').Append(c); else if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4")); else sb.Append(c); }
            return sb.Append('"').ToString();
        }
        /// <summary>Back to the hub (the game stops, its creatures leave).</summary>
        public static void Close() => Call("close");
        /// <summary>Whether the game went back to the hub itself (its back orb, YARD GAMES on the results).</summary>
        public static bool Closed => Rt.Truthy(Ask("closed"));

        /// <summary>The stage's children, bottom to top (svg layers, creature layers .yg-crl, the HUD, the cards).</summary>
        public static List<V> Stage()
        {
            var o = new List<V>();
            if (Ask("stage").O is JsArray a) for (int i = 0; i < a.Len; i++) if (a.At(i).O is JsObject) o.Add(a.At(i));
            return o;
        }
        public static string Tag(V el) => Rt.ToStr(Rt.Get(el, "localName"));
        public static string Class(V el) { var c = Rt.Invoke(el, "getAttribute", "class"); return c.IsNullish ? "" : Rt.ToStr(c); }
        public static bool Has(V el, string cls) => (" " + Class(el) + " ").Contains(" " + cls + " ");
        public static List<V> Children(V el) => Children(el, null);
        /// <summary>(2026-12-19, round 6) The element children into `into` (cleared first; a new list when null), sized once:
        /// a yard layer's ~640 children grew a new list every frame (Ping-Pong's backdrop: ~30 KB of garbage a frame).</summary>
        public static List<V> Children(V el, List<V> into)
        {
            var a = Rt.Get(el, "childNodes").O as JsArray;
            var o = into ?? new List<V>(a != null ? a.Len : 0);
            o.Clear();
            if (a != null) for (int i = 0; i < a.Len; i++) if (a.At(i).O is JsObject && Rt.ToNum(Rt.Get(a.At(i), "nodeType")) == 1) o.Add(a.At(i));
            return o;
        }
        /// <summary>A creature's host div: [left, top, width, height] % of the stage, its turn (deg) about (ox, oy) % of its
        /// box, its z-index, hidden (visibility), gone (display none).</summary>
        public static double[] Box(V host)
        {
            var a = Ask("box", host).O as JsArray; var o = new double[10];
            if (a != null) for (int i = 0; i < Math.Min(10, a.Len); i++) o[i] = Rt.ToNum(a.At(i));
            return o;
        }
        /// <summary>A stage layer's own CSS transform and opacity (yard-host.js layer): [translateX %, translateY %, scale,
        /// origin x %, origin y %, opacity], or null when it has none.</summary>
        public static double[] Layer(V el)
        {
            if (!(Call("layer", el).O is JsArray a)) return null;
            var o = new double[6]; for (int i = 0; i < Math.Min(6, a.Len); i++) o[i] = Rt.ToNum(a.At(i));
            return o;
        }
        public static V FirstSvg(V el) => Dom.FirstSvg(el);
        public static string Markup(V el) => Dom.Serialize(el);

        /// <summary>The intro poster's element (.yg-iart: the poster's &lt;svg&gt;, the creatures in it as stills).</summary>
        public static V Art() => Ask("el", "art");

        /// <summary>Whether a poster's creature is still being posed (yg-intros.js posterRig: each slot's rig runs in a host
        /// of its own, fixed at left -5000px in the body, until its still is kept and the host goes; after that nothing
        /// changes the poster). Read only.</summary>
        public static bool PosterRigsRunning() => RigThread.Here(() =>
        {
            var body = Rt.Get(Rt.G("document"), "body");
            if (!(Rt.Get(body, "childNodes").O is JsArray a)) return false;
            for (int i = 0; i < a.Len; i++)
            {
                var c = a.At(i);
                if (!(c.O is JsObject) || Rt.ToNum(Rt.Get(c, "nodeType")) != 1) continue;
                var st = Rt.Get(c, "style");
                if (st.O is JsObject && Rt.ToStr(Rt.Get(st, "left")) == "-5000px") return true;
            }
            return false;
        });

        /// <summary>A finger on the stage, in stage units ("pointerdown" | "pointermove" | "pointerup").</summary>
        public static void Pointer(string type, double x, double y) => Call("pointer", type, x, y);
        /// <summary>A card's button: "play", "iback", "back", ("opt", i), ("res", i).</summary>
        public static void Click(string what, int i = 0) { var el = Call("el", what, i); if (!el.IsNullish) Call("click", el); }
        /// <summary>One of a game's own buttons (Hopscotch's), pressed: the i-th of the drawn row (YardUi.Bar). The host's
        /// 'btn' counts every button of the HUD, its back button too (2026-12-24: Hop did nothing, Split hopped, Leap
        /// split), so that one is passed over here.</summary>
        public static void Press(int i)
        {
            var back = Call("el", "back");
            for (int k = 0; ; k++)
            {
                var el = Call("el", "btn", k);
                if (el.IsNullish) return;
                if (ReferenceEquals(el.O, back.O)) continue;
                if (i-- == 0) { Call("press", el); return; }
            }
        }
        /// <summary>One of Slide & Splash's lane arrows, pressed (it moves you a lane on pointerdown).</summary>
        public static void PadPress(int i) { var el = Call("el", "pad", i); if (!el.IsNullish) Call("press", el); }
        /// <summary>(measuring only, PerfLab slidekmh) the game's speed held at `v` while it rides (its `_setV` test hook;
        /// Slide & Splash's): a tour reaches the landing at a set speed.</summary>
        public static void HoldSpeed(double v) => Small(() =>
        {
            var cur = Rt.Get(Rt.G("YardGames"), "_cur"); if (cur.IsNullish) return;
            var inst = Rt.Get(cur, "inst"); if (inst.IsNullish || Rt.Get(inst, "_setV").IsNullish) return;
            string ph = Rt.ToStr(Rt.Get(Rt.Invoke(inst, "_state"), "phase"));
            if (ph == "ride" || ph == "ramp") Rt.Invoke(inst, "_setV", v);
        });
        /// <summary>(measuring only, PerfLab slidebot) the game steers itself, `k` how well 0..1 (its `_bot` test hook).</summary>
        public static void Bot(double k) => Small(() =>
        {
            var cur = Rt.Get(Rt.G("YardGames"), "_cur"); if (cur.IsNullish) return;
            var inst = Rt.Get(cur, "inst"); if (inst.IsNullish || Rt.Get(inst, "_bot").IsNullish) return;
            Rt.Invoke(inst, "_bot", k);
        });
        /// <summary>(measuring only, PerfLab slidepace) how often the pool's creatures are drawn (yg-slide.js pace).</summary>
        public static void Pace(int nm) => Small(() => Rt.Set(Rt.GlobalV, "__ygPace", (double)nm));
        /// <summary>The synth sounds asked for since the last call (YardGames.SFX's names).</summary>
        public static string[] Sfx()
        {
            if (!(Ask("sfx").O is JsArray a) || a.Len == 0) return Array.Empty<string>();
            var o = new string[a.Len]; for (int i = 0; i < a.Len; i++) o[i] = Rt.ToStr(a.At(i)); return o;
        }
        /// <summary>The bests and plays as the page keeps them (localStorage yardgames.v1), JSON, or null.</summary>
        public static string Saved() { var s = Call("saved"); return s.IsNullish ? null : Rt.ToStr(s); }

        static string S(V o, string k) { var v = Rt.Get(o, k); return v.IsNullish ? "" : Rt.ToStr(v); }
        static double N(V o, string k) => Rt.ToNum(Rt.Get(o, k));
        static IEnumerable<V> Each(V o, string k) { if (Rt.Get(o, k).O is JsArray a) for (int i = 0; i < a.Len; i++) yield return a.At(i); }

        /// <summary>What Unity draws itself, now.</summary>
        public static YardUi Ui()
        {
            // (round 6: the wait for the rig's thread, the realm's ui() with its microtasks, and the parse timed apart: the
            //  result card's first frame spent 20-70 ms in "yard: ui state")
            long w0 = SquishSquad.App.PerfLog.Mark(), r0 = 0, r1 = 0;
            var json = RigThread.Here(() => { r0 = SquishSquad.App.PerfLog.Mark(); var v = Rt.Invoke(Y, "ui"); long m = SquishSquad.App.PerfLog.Mark(); Rt.RunMicrotasks(); r1 = m; return v; });
            long p0 = SquishSquad.App.PerfLog.Mark();
            Span("yard: ui wait", w0, r0); Span("yard: ui js", r0, r1); Span("yard: ui microtasks", r1, p0);
            var o = Rt.Invoke(Rt.G("JSON"), "parse", json);
            var u = new YardUi { W = N(o, "W"), H = N(o, "H"), Phase = S(o, "phase"), Title = S(o, "ttl"), Score = S(o, "score"), Time = S(o, "time"), Hint = S(o, "hint"), Hurry = Rt.Truthy(Rt.Get(o, "hurry")), TimeIcon = S(o, "icon") };
            { var hv = Rt.Get(o, "hearts"); u.Hearts = hv.IsNullish ? -1 : (int)Rt.ToNum(hv); }
            var cb = Rt.Get(o, "combo");
            if (cb.O is JsObject)
            {
                u.ComboN = (int)N(cb, "n"); u.ComboBest = (int)N(cb, "best"); u.ComboCoins = (int)N(cb, "coins"); u.ComboId = (int)N(cb, "id"); u.ComboWon = (int)N(cb, "won");
                u.ComboFrom = (int)N(cb, "from"); u.ComboTo = (int)N(cb, "to"); u.ComboX = N(cb, "x"); u.ComboY = N(cb, "y");
            }
            foreach (var e in Each(o, "extra"))
            {
                if (S(e, "kind") == "pill")
                {
                    var p = new YardUi.Pill { Css = S(e, "css"), Text = S(e, "text") };
                    foreach (var s in Each(e, "spans")) p.Spans.Add((Rt.ToStr(Rt.GetIdx(s, 0)), Rt.ToStr(Rt.GetIdx(s, 1))));
                    u.Pills.Add(p);
                }
                else
                {
                    var b = new YardUi.Buttons { Css = S(e, "css") };
                    foreach (var x in Each(e, "buttons")) b.List.Add(new YardUi.Button { Label = S(x, "label"), Color = S(x, "color"), Css = S(x, "css"), Icon = S(x, "icon") });
                    u.Bar = b;
                }
            }
            foreach (var p in Each(o, "pad")) u.Pad.Add((Rt.Truthy(Rt.Get(p, "right")), S(p, "icon")));
            foreach (var t in Each(o, "toasts"))
                u.Toasts.Add(new YardUi.Toast { Id = (int)N(t, "id"), Text = S(t, "text"), Color = S(t, "col"), X = N(t, "x"), Y = N(t, "y"), Big = Rt.Truthy(Rt.Get(t, "big")) });
            var i = Rt.Get(o, "intro");
            if (i.O is JsObject)
            {
                var s = new YardUi.Intro { Best = S(i, "best"), Color = S(i, "color") };
                foreach (var h in Each(i, "how")) s.How.Add(Rt.ToStr(h));
                foreach (var p in Each(i, "opts")) s.Opts.Add((S(p, "label"), Rt.Truthy(Rt.Get(p, "on")), S(p, "lock")));
                foreach (var p in Each(i, "lens")) s.Lens.Add((S(p, "label"), Rt.Truthy(Rt.Get(p, "on")), S(p, "lock")));
                u.IntroSheet = s;
            }
            var r = Rt.Get(o, "result");
            if (r.O is JsObject)
            {
                var res = new YardUi.Result { Title = S(r, "title"), Score = S(r, "score"), Sub = S(r, "sub"), Coins = S(r, "coins"), Stars = (int)N(r, "stars"), Best = u.ComboBest };
                foreach (var l in Each(r, "lines")) res.Lines.Add((Rt.ToStr(Rt.GetIdx(l, 0)), (int)Rt.ToNum(Rt.GetIdx(l, 1))));
                foreach (var b in Each(r, "buttons")) res.Buttons.Add(Rt.ToStr(b));
                u.Res = res;
            }
            return u;
        }

        /// <summary>The ui as yard-host.js writes it (tests and logs).</summary>
        static void Span(string what, long a, long b) { if (a != 0 && b != 0) SquishSquad.App.PerfLog.AddMs(what, (b - a) * 1000.0 / System.Diagnostics.Stopwatch.Frequency); }
        public static string UiJson() => Rt.ToStr(Ask("ui"));
    }
}
