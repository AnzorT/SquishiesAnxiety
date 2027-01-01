// Developer mode, full screen (the user, 2026-12-17: "open a full screen dashboard that i will have option to set my
// coins, gems and also my level ... buttons there to reset all my stats ... a plug that can turn on/off all the levels
// opened ... god mode"), opened from Settings' "Developer mode" row (DevDashboardScreen hosts it). Settings' look: the
// wood, the back orb and the gold title, one cream sheet, here in three columns:
//   WALLET          Coins and Gems (a box to type a number in, quick buttons), Level (− box +, quick levels)
//   TESTING         All levels open, God mode, Full needs, Free purchases (DevTools: they count only on a tester account; the last
//                   one 2026-12-28), Ads as in Europe (2026-12-28: the ad permission popup, App/Ads.cs), FPS counter
//   REPLAY & RESET  the Deals streak's next day / start over, the level road's prizes again, the tutorial again, the gem
//                   jar filled up (2026-12-27, the user: "and then ... i will see the animation": OnJarFilled), what's
//                   bought once forgotten so it can be bought again (2026-12-28), and RESET EVERYTHING (a second tap within 3 s does it)
// In the design's 393-tall units (royal Stage). The host makes the calls: OnCall (the testWallet function: it answers
// with the new coins / gems / level, shown at once, so a second + counts from the new level), OnSwitch, OnReplayTutorial,
// OnReset. Typing goes through the host (Focused / SetText / Commit: App/TextEntry on the phone's keyboard).
// Speed (OPTIMIZATION.md): the wood, the header, the sheet (badges, names, headings, notes) and every button are made
// once and kept; a press only shrinks a piece; a number box is made again only when its text, focus or caret change;
// a switch only moves and fades its parts (Settings' TogglePieces); the stage-scaled markup is cached (Kit.Staged).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class DevDashboardView : IScreenView
    {
        public readonly float ScreenW, ScreenH, K, SW, SH = 393;
        /// <summary>The account has the tester claim (DevTools.Tester): the header says so, and the TESTING note.</summary>
        public readonly bool Tester;
        public double Coins, Gems;
        public int Level;

        public Action OnBack, OnReplayTutorial;
        /// <summary>testWallet with this data ({ coins } / { gems } / { level } / { streak } / { road } / { jar } / { purchases }): its answer.</summary>
        public Func<IDictionary<string, object>, Task<object>> OnCall;
        /// <summary>The gem jar was filled, from this many gems to this many: the host shows it filling up in the Shop.</summary>
        public Action<double, double> OnJarFilled;
        /// <summary>A switch flipped: "all" (All levels open), "god" (God mode), "needs" (Full needs), "buys" (Free purchases), "europe" (Ads as in Europe), "fps" (FPS counter), and its new state.</summary>
        public Action<string, bool> OnSwitch;
        /// <summary>RESET EVERYTHING confirmed: the host resets the account and the device and starts the app again.</summary>
        public Func<Task> OnReset;

        /// <summary>The number box being typed in ("coins", "gems", "level"; null: none). The host opens the keyboard.</summary>
        public string Focused { get; private set; }
        public bool CaretOn = true;
        public string Toast { get; private set; }

        readonly Ticker _t;
        readonly Dictionary<string, (AnimatedValue pos, AnimatedValue press)> _tg = new Dictionary<string, (AnimatedValue, AnimatedValue)>();
        readonly Dictionary<string, bool> _on = new Dictionary<string, bool>();
        readonly Dictionary<string, string> _draft = new Dictionary<string, string>();

        /// <summary>Who to make a tester (tools/admin/tester.mjs add <id>): nobody has an email any more.</summary>
        public string PlayerId;
        public DevDashboardView(float screenW, float screenH, Ticker ticker, bool tester, double coins, double gems, int level, bool allLevels, bool god, bool fullNeeds, bool freeBuys, bool fps, bool europe = false)
        {
            _t = ticker; Tester = tester; Coins = coins; Gems = gems; Level = level;
            ScreenW = screenW; ScreenH = screenH; K = StageK(screenW, screenH); SW = Math.Max(screenW, screenH) / K;
            Audio.Snd.Play("popOpen");
            _on["all"] = allLevels; _on["god"] = god; _on["needs"] = fullNeeds; _on["buys"] = freeBuys; _on["europe"] = europe; _on["fps"] = fps;
            foreach (var k in _on.Keys) _tg[k] = (new AnimatedValue(_on[k] ? 1 : 0), new AnimatedValue(0));
            Layout();
        }

        public bool On(string k) => _on.TryGetValue(k, out var v) && v;

        /// <summary>The profile changed (the feed): the numbers follow, unless one is being typed or a call is out.</summary>
        public void SetWallet(double coins, double gems, int level)
        {
            if (_out > 0) return;
            Coins = coins; Gems = gems; Level = level;
        }

        /// <summary>The FPS counter switched elsewhere: its switch follows.</summary>
        public void SetFps(bool on) { if (On("fps") != on) { _on["fps"] = on; Spring("fps"); } }

        // ---- typing ---------------------------------------------------------------------------------------------------
        public string TextOf(string field) => _draft.TryGetValue(field, out var d) ? d : Shown(field);
        string Shown(string field) => field == "coins" ? Num(Coins) : field == "gems" ? Num(Gems) : Level.ToString(CultureInfo.InvariantCulture);
        static string Num(double v) => Math.Round(v).ToString("0", CultureInfo.InvariantCulture);

        public void SetText(string field, string text)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var c in text ?? "") if (c >= '0' && c <= '9') sb.Append(c);
            int max = field == "level" ? 3 : 8;
            _draft[field] = sb.Length > max ? sb.ToString(0, max) : sb.ToString();
        }

        /// <summary>The keyboard closed (Done) or a tap elsewhere: the typed number is set (if it's a new one).</summary>
        public void Commit()
        {
            var f = Focused;
            Focused = null;
            if (f == null || !_draft.TryGetValue(f, out var d)) return;
            _draft.Remove(f);
            if (d == "" || !double.TryParse(d, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) || d == Shown(f)) return;
            if (f == "level") SetLevel((int)Math.Max(1, Math.Min(999, v)));
            else if (f == "coins") { Coins = v; Call(new Dictionary<string, object> { ["coins"] = v }, $"Coins set to {Num(v)}"); }
            else { Gems = v; Call(new Dictionary<string, object> { ["gems"] = v }, $"Gems set to {Num(v)}"); }
        }

        /// <summary>Android's back: the number box first (nothing set), then the screen.</summary>
        public void Back()
        {
            if (Focused != null) { _draft.Remove(Focused); Focused = null; }
            else OnBack?.Invoke();
        }

        // ---- the calls ------------------------------------------------------------------------------------------------
        int _out, _seq;   // calls still out; the last one made (only its answer moves the numbers)

        void SetLevel(int lv)
        {
            Level = lv;
            Call(new Dictionary<string, object> { ["level"] = (double)lv }, $"Level {lv}");
        }

        // the jar filled: over to the Shop, where it's seen filling (a server from before 2026-12-27 answers without `jar`)
        string JarFilled(IDictionary<string, object> r)
        {
            var j = Prof.Map(Prof.Get(r, "jar"));
            if (j == null) return "Update the server functions first";
            OnJarFilled?.Invoke(Prof.Num(Prof.Get(j, "from")), Prof.Num(Prof.Get(j, "gems")));
            return "The gem jar is full";
        }

        // `then`: what the answer means, and what to say
        async void Call(Dictionary<string, object> data, string done, Func<IDictionary<string, object>, string> then = null)
        {
            int me = ++_seq;
            _out++;
            Flash("Saving…", 0);
            try
            {
                var res = OnCall != null ? await OnCall(data) : null;
                _out--;
                if (me == _seq && res is IDictionary<string, object> r)
                {
                    if (Prof.Get(r, "coins") != null) Coins = Prof.Num(Prof.Get(r, "coins"));
                    if (Prof.Get(r, "gems") != null) Gems = Prof.Num(Prof.Get(r, "gems"));
                    if (Prof.Get(r, "level") != null) Level = (int)Prof.Num(Prof.Get(r, "level"));
                }
                if (me == _seq) Flash(then == null ? done : then(res as IDictionary<string, object>));
            }
            catch (Exception e)
            {
                _out--;
                Flash(e is Backend.FunctionsException fe && fe.Code == "permission-denied" ? "Not a tester account: the server said no" : "Could not set it. Try again!", 3000);
            }
        }

        async void Reset()
        {
            Flash("Resetting everything…", 0);
            try { if (OnReset != null) await OnReset(); }
            catch (Exception e)
            {
                Flash(e is Backend.FunctionsException fe && fe.Code == "permission-denied" ? "Not a tester account: the server said no" : "Could not reset. Try again!", 3000);
            }
        }

        void Flash(string t, double ms = 2000)
        {
            Toast = t;
            if (ms > 0) _t.SetTimeout(() => { if (Toast == t) Toast = null; }, ms);
        }

        // ---- layout (the design's units) ------------------------------------------------------------------------------
        static readonly string[] GOLD = { "#fff3b0", "#ffd24a", "#f2a01e" }, VIOLET = { "#e8dcff", "#a982ff", "#6a3fe0" },
            ORANGE = { "#ffe0a8", "#ffaa44", "#e57812" }, GREEN = { "#d6f8b0", "#80d850", "#44a422" },
            PINK = { "#ffc4dc", "#ff7aac", "#e2477f" }, TEAL = { "#c4fff2", "#40dac2", "#12a690" }, PURPLE = { "#e2d0ff", "#a982ff", "#7650e0" };
        const string COIN_D = "M12 3.5a8.5 8.5 0 1 0 0 17a8.5 8.5 0 1 0 0-17Z M12 7.5v9 M9.5 9.5h3.8a1.7 1.7 0 0 1 0 3.4h-2.6a1.7 1.7 0 0 0 0 3.4h3.8";
        const string GEM_D = "M7 4.5h10l3.5 4.5L12 20L3.5 9Z M3.5 9h17 M9.5 4.5L12 20 M14.5 4.5L12 20";
        const string STAR_D = "M12 3.5l2.5 5.3 5.8.7-4.3 4 1.1 5.8L12 16.5l-5.1 2.8 1.1-5.8-4.3-4 5.8-.7Z";
        const string UNLOCK_D = "M5.5 11h13v9.5h-13Z M8.5 11V7.5a3.5 3.5 0 0 1 6.8-1.2 M12 14.5v2.5";
        const string SHIELD_D = "M12 3l7.5 3v5.2c0 4.6-3.2 8.2-7.5 9.8c-4.3-1.6-7.5-5.2-7.5-9.8V6Z M8.8 12.2l2.2 2.2 4.4-4.4";
        const string HEART_D = "M12 20l-7.3-7.2a4.7 4.7 0 0 1 6.6-6.6l.7.7.7-.7a4.7 4.7 0 0 1 6.6 6.6Z";
        const string TAG_D = "M12.2 3.5h7a1.3 1.3 0 0 1 1.3 1.3v7L12 20.3a1.6 1.6 0 0 1-2.3 0L3.7 14.3a1.6 1.6 0 0 1 0-2.3Z M16 8h.01";
        const string MEGAPHONE_D = "M4 9.5v5h3.5l9 4.5V5l-9 4.5Z M19.5 9.5a4 4 0 0 1 0 5 M8 14.5l1.2 5h2.6";
        const string GAUGE_D = "M3.6 17.5a9 9 0 1 1 16.8 0 M12 16l4-5.5 M12 16h.01";

        static readonly TextStyle LabelT = T(Display, 16, INK);
        static readonly TextStyle SubT = T(Display, 13.5f, INK);
        static readonly TextStyle CaptionT = T(Body, 11, "#a97b4f");
        static readonly TextStyle HeadT = T(Display, 12.5f, "#b8844e", 1.6f);
        static readonly TextStyle NoteT = T(Heavy, 13, CREAM, 0, 0, Outline3(INK, 1.6f));
        static readonly TextStyle InputT = T(Heavy, 15, INK);
        static readonly TextStyle ToastT = T(Kit.Display, 14, INK);

        const float PAD = 20, GAP = 30, TOP = 66, HEAD_Y = 14, ROW_Y = 38, SWITCH_H = 46, BADGE = SettingsView.BADGE, LABEL_X = 46, CHIP_H = 26, FIELD_H = 30;
        float _sx, _sw, _sh, _colW;

        sealed class Chip { public string Id, Label, Tone; public Frame At; public Action Do; public string Svg; }
        readonly List<Chip> _chips = new List<Chip>();
        readonly Dictionary<string, Frame> _fields = new Dictionary<string, Frame>(), _switches = new Dictionary<string, Frame>();
        Frame _reset, _resetNote;

        float ColX(int c) => _sx + PAD + c * (_colW + GAP);

        void Layout()
        {
            _sw = Math.Min(SW - 44, 820);
            _sx = (SW - _sw) / 2;
            _sh = SH - TOP - 14;
            _colW = (_sw - 2 * PAD - 2 * GAP) / 3;
            float y0 = TOP;

            // WALLET: Coins, Gems, Level, each a row (badge, name, box) and a row of quick buttons under it
            float x = ColX(0), cw = _colW;
            void Chips(float y, params (string id, string label, string tone, Action a)[] cs)
            {
                float gap = 6, w = (cw - LABEL_X - gap * (cs.Length - 1)) / cs.Length;
                for (int i = 0; i < cs.Length; i++)
                    _chips.Add(new Chip { Id = cs[i].id, Label = cs[i].label, Tone = cs[i].tone, Do = cs[i].a, At = new Frame(x + LABEL_X + i * (w + gap), y, w, CHIP_H) });
            }
            float ry = y0 + ROW_Y;
            _fields["coins"] = new Frame(x + cw - 100, ry + (BADGE - FIELD_H) / 2, 100, FIELD_H);
            Chips(ry + 42, ("c1k", "+1K", "gold", () => AddCoins(1000)), ("c10k", "+10K", "gold", () => AddCoins(10000)), ("c0", "0", "gold", () => SetCoins(0)));
            ry += 80;
            _fields["gems"] = new Frame(x + cw - 100, ry + (BADGE - FIELD_H) / 2, 100, FIELD_H);
            Chips(ry + 42, ("g100", "+100", "violet", () => AddGems(100)), ("g1k", "+1K", "violet", () => AddGems(1000)), ("g0", "0", "violet", () => SetGems(0)));
            ry += 80;
            _fields["level"] = new Frame(x + cw - 28 - 6 - 52, ry + (BADGE - FIELD_H) / 2, 52, FIELD_H);
            _chips.Add(new Chip { Id = "lvminus", Label = "−", Tone = "step", Do = () => SetLevel(Math.Max(1, Level - 1)), At = new Frame(x + cw - 28 - 6 - 52 - 6 - 28, ry + (BADGE - 28) / 2, 28, 28) });
            _chips.Add(new Chip { Id = "lvplus", Label = "+", Tone = "step", Do = () => SetLevel(Math.Min(999, Level + 1)), At = new Frame(x + cw - 28, ry + (BADGE - 28) / 2, 28, 28) });
            Chips(ry + 42, ("lv1", "1", "fire", () => SetLevel(1)), ("lv5", "5", "fire", () => SetLevel(5)), ("lv10", "10", "fire", () => SetLevel(10)), ("lv20", "20", "fire", () => SetLevel(20)));

            // TESTING: six switches
            x = ColX(1);
            ry = y0 + ROW_Y;
            foreach (var k in new[] { "all", "god", "needs", "buys", "europe", "fps" })
            {
                _switches[k] = new Frame(x + cw - SettingsView.TW, ry + (BADGE - SettingsView.TH - 3) / 2, SettingsView.TW, SettingsView.TH + 3);
                ry += SWITCH_H;
            }

            // REPLAY & RESET
            x = ColX(2);
            ry = y0 + ROW_Y + 22;
            void Row2(float y, params (string id, string label, Action a)[] cs)
            {
                float gap = 6, w = (cw - gap * (cs.Length - 1)) / cs.Length;
                for (int i = 0; i < cs.Length; i++)
                    _chips.Add(new Chip { Id = cs[i].id, Label = cs[i].label, Tone = "pink", Do = cs[i].a, At = new Frame(x + i * (w + gap), y, w, CHIP_H) });
            }
            Row2(ry, ("snext", "Next day", () => Call(new Dictionary<string, object> { ["streak"] = "next" }, "Next day ready in Deals")),
                ("sreset", "Start over", () => Call(new Dictionary<string, object> { ["streak"] = "reset" }, "Streak back to day 1")));
            ry += 56;
            Row2(ry, ("road", "Claim again", () => Call(new Dictionary<string, object> { ["road"] = "replay" }, "LEVEL UP shows on the menu")),
                ("tut", "Play again", () => { OnReplayTutorial?.Invoke(); Flash("The tutorial starts on the menu"); }));
            ry += 56;
            Row2(ry, ("jar", "Fill it up", () => Call(new Dictionary<string, object> { ["jar"] = "fill" }, null, JarFilled)),
                ("buyreset", "Buy again", () => Call(new Dictionary<string, object> { ["purchases"] = "reset" }, "Everything can be bought again")));
            ry += 42;
            _reset = new Frame(x, ry, cw, 44);
            _resetNote = new Frame(x, ry + 44 + 7, cw, 34);
        }

        void AddCoins(double n) { Coins += n; Call(new Dictionary<string, object> { ["coins"] = Coins }, $"Coins: {Num(Coins)}"); }
        void SetCoins(double n) { Coins = n; Call(new Dictionary<string, object> { ["coins"] = n }, $"Coins: {Num(n)}"); }
        void AddGems(double n) { Gems += n; Call(new Dictionary<string, object> { ["gems"] = Gems }, $"Gems: {Num(Gems)}"); }
        void SetGems(double n) { Gems = n; Call(new Dictionary<string, object> { ["gems"] = n }, $"Gems: {Num(n)}"); }

        void Switch(string k)
        {
            _on[k] = !On(k);
            Spring(k);
            OnSwitch?.Invoke(k, _on[k]);
            if (k != "fps" && !Tester) Flash("This account isn't a tester: the switch does nothing", 3000);
            else if (k == "all") Flash(_on[k] ? "Every level is open" : "Levels as you reached them");
            else if (k == "god") Flash(_on[k] ? "God mode: no hearts lost" : "God mode off");
            else if (k == "buys") Flash(_on[k] ? "Shop prices are free: tap one to get it" : "Shop prices cost real money again");
            else if (k == "europe") Flash(_on[k] ? "The ad popup comes on the menu, each time you start" : "Ads as where you are");
            else if (k == "needs") Flash(_on[k] ? "Every squishy is fed, clean and rested" : "Needs drop again from full");
        }

        void Spring(string k) => Animated.Spring(_tg[k].pos, new SpringConfig { ToValue = On(k) ? 1 : 0, Friction = 6, Tension = 140, UseNativeDriver = true }).Start();

        // ---- the pointer (screen dp → design units) --------------------------------------------------------------------
        string _down, _pressed;
        double _armedUntil = -1;

        string Hit(float x, float y)
        {
            bool In(Frame r, float slop = 0) => x >= r.X - slop && x < r.Right + slop && y >= r.Y - slop && y < r.Bottom + slop;
            if (In(new Frame(16, 15, 40, 40), 8)) return "back";
            foreach (var c in _chips) if (In(c.At, 3)) return "chip:" + c.Id;
            foreach (var kv in _fields) if (In(kv.Value, 4)) return "field:" + kv.Key;
            foreach (var kv in _switches)
            {
                // (the whole row: the badge, the name and the switch)
                var s = kv.Value;
                if (In(new Frame(ColX(1), s.Y - 6, _colW, s.H + 12))) return "switch:" + kv.Key;
            }
            if (In(_reset, 3)) return "reset";
            return null;
        }

        public void Down(float sx, float sy)
        {
            _down = _pressed = Hit(sx / K, sy / K);
            if (_down != null && _down.StartsWith("switch:")) Motion.Timing(_tg[_down.Substring(7)].press, 1, 90, Motion.OutQuad).Start();
        }

        public void Move(float sx, float sy)
        {
            if (_down != null) _pressed = Hit(sx / K, sy / K) == _down ? _down : null;
        }

        public void Up(float sx, float sy)
        {
            var h = Hit(sx / K, sy / K);
            var d = _down;
            _down = _pressed = null;
            if (d != null && d.StartsWith("switch:")) Motion.Timing(_tg[d.Substring(7)].press, 0, 90, Motion.OutQuad).Start();
            // a tap anywhere but its box sets what was typed
            if (Focused != null && h != "field:" + Focused) Commit();
            if (h == null || h != d) return;
            Audio.Snd.Play("tap");
            if (h == "back") OnBack?.Invoke();
            else if (h.StartsWith("field:")) Focused = h.Substring(6);
            else if (h.StartsWith("switch:")) Switch(h.Substring(7));
            else if (h.StartsWith("chip:")) { foreach (var c in _chips) if ("chip:" + c.Id == h) { c.Do(); break; } }
            else if (h == "reset")
            {
                if (_t.Now < _armedUntil) { _armedUntil = -1; Reset(); }
                else { _armedUntil = _t.Now + 3000; Flash("Tap again to reset everything", 3000); }
            }
        }

        bool Armed => _t.Now < _armedUntil;

        // ---- the pieces ------------------------------------------------------------------------------------------------
        string _wood, _title, _note, _sheet, _toast, _toastFor, _resetOn, _resetOff;
        float _titleW, _titleH, _noteW, _noteH;
        readonly Dictionary<string, (string key, string svg)> _fieldSvg = new Dictionary<string, (string, string)>();
        readonly Dictionary<string, (string src, string svg)> _staged = new Dictionary<string, (string, string)>();

        public List<ScreenPiece> Pieces()
        {
            var list = new List<ScreenPiece>(48);
            _wood ??= WoodBg(SW, SH);
            list.Add(Piece("bg", _wood, SW, SH, 0, 0, 1, null, 0));
            Header(list);
            _sheet ??= SheetSvg();
            list.Add(Piece("sheet", _sheet, _sw, _sh, _sx, TOP, 1, null, 8));
            foreach (var c in _chips)
            {
                c.Svg ??= ChipSvg(c);
                list.Add(Piece("chip-" + c.Id, c.Svg, c.At.W, c.At.H + 2, c.At.X, c.At.Y, 1, Shrink(_pressed == "chip:" + c.Id, c.At.W / 2, c.At.H / 2), 4));
            }
            foreach (var kv in _fields) Field(list, kv.Key, kv.Value);
            foreach (var kv in _switches) SettingsView.TogglePieces(list, "dev-" + kv.Key, kv.Value, _tg[kv.Key].pos.GetValue(), _tg[kv.Key].press.GetValue());
            bool armed = Armed;
            if (armed) _resetOn ??= ResetSvg(true); else _resetOff ??= ResetSvg(false);
            list.Add(Piece(armed ? "reset-on" : "reset", armed ? _resetOn : _resetOff, _reset.W, _reset.H + 3, _reset.X, _reset.Y, 1, Shrink(_pressed == "reset", _reset.W / 2, _reset.H / 2), 8));
            if (Toast != null)
            {
                var tb = new Frame(SW * 0.3f, SH - 52, SW * 0.4f, 34);
                if (_toastFor != Toast)
                {
                    _toastFor = Toast;
                    var s = new UiSvg(tb.W, tb.H);
                    Plaque(s, 0, 0, tb.W, tb.H, "gold");
                    s.Text(Ellipsize(Toast, ToastT, tb.W - 20), 10, (tb.H - LH(ToastT)) / 2, ToastT, tb.W - 20, 0.5f);
                    _toast = s.Markup;
                }
                list.Add(Piece("toast", _toast, tb.W, tb.H, tb.X, tb.Y));
            }
            return Staged(list, K, _staged);
        }

        static Affine Shrink(bool held, double cx, double cy) =>
            held ? Affine.Translate(cx, cy) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-cx, -cy) : Affine.Identity;

        void Header(List<ScreenPiece> list)
        {
            list.Add(Piece("orb-back", Xml("orb-back"), 40, 40, 16, 15, 1, _pressed == "back" ? About(40, 40, Affine.ScaleBy(0.92, 0.92)) : (Affine?)null));
            if (_title == null)
            {
                (_titleW, _titleH) = LetteringSize("Developer mode", 30);
                var s = new UiSvg(_titleW, _titleH);
                Lettering(s, "Developer mode", "gold", 30, 0, 0);
                _title = s.Markup;
                var tb = TextBox(Tester ? "Tester account" : PlayerId != null ? "Not a tester yet. Your player id (copied): " + PlayerId : "Not a tester account (tools/admin/tester.mjs): only the FPS counter works", NoteT);
                _note = tb.Markup; _noteW = tb.W; _noteH = tb.H;
            }
            list.Add(Piece("title", _title, _titleW, _titleH, 16 + 40 + 12, 12 + (46 - _titleH) / 2));
            list.Add(Piece("note", _note, _noteW, _noteH, 16 + 40 + 12 + _titleW + 12, 12 + (46 - _noteH) / 2 + 1, 1, null, 4));
        }

        // the cream sheet (Settings' SheetSvg): the plaque, the headings, the lines between the columns, the rows' badges
        // and names, the REPLAY & RESET names, the notes
        string SheetSvg()
        {
            var s = new UiSvg(_sw, _sh);
            const float R = 26, RING = 2, LIP = 5, RIM = 4;
            s.Box(-RING, -RING + LIP, _sw + 2 * RING, _sh + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(-RING, -RING, _sw + 2 * RING, _sh + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(0, 0, _sw, _sh, new BoxStyle { Radius = R, Gradient = new[] { "#ffeccb", "#e2ab6c", "#b9783c" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(RIM, RIM, _sw - 2 * RIM, _sh - 2 * RIM, new BoxStyle { Radius = R - RIM, Gradient = new[] { "#fffdf6", "#fff5e2", "#fbe8c8" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            float L(int c) => PAD + c * (_colW + GAP);
            void Head(int c, string text, string note = null)
            {
                s.Text(text, L(c) + 2, HEAD_Y, HeadT);
                if (note != null) s.Text(note, L(c) + 2 + W(text, HeadT) + 10, HEAD_Y + (LH(HeadT) - LH(CaptionT)) / 2 + 0.5f, CaptionT);
            }
            Head(0, "WALLET");
            Head(1, "TESTING", "Tester only");
            Head(2, "REPLAY & RESET");
            for (int c = 0; c < 2; c++)
                s.Box(L(c) + _colW + GAP / 2 - 1, HEAD_Y + 4, 2, _sh - HEAD_Y - 4 - 18, new BoxStyle { Radius = 1, Background = "rgba(170,112,56,0.16)" });
            void Line(int c, float y) => s.Box(L(c) + LABEL_X, y, _colW - LABEL_X, 1.5f, new BoxStyle { Background = "rgba(170,112,56,0.2)" });
            // WALLET's rows
            float ry = ROW_Y;
            foreach (var (label, fill, icon) in new[] { ("Coins", GOLD, COIN_D), ("Gems", VIOLET, GEM_D), ("Level", ORANGE, STAR_D) })
            {
                SettingsView.Badge(s, L(0), ry, fill, icon);
                s.Text(label, L(0) + LABEL_X, ry + (BADGE - LH(LabelT)) / 2 - 1, LabelT);
                if (label != "Level") Line(0, ry + 74);
                ry += 80;
            }
            // TESTING's switches' rows
            ry = ROW_Y;
            foreach (var (label, caption, fill, icon) in new[] { ("All levels open", "Every level on the maps", GREEN, UNLOCK_D), ("God mode", "No hearts lost in games", PINK, SHIELD_D), ("Full needs", "Food, bath, sleep full", ORANGE, HEART_D), ("Free purchases", "Shop buys cost nothing", GOLD, TAG_D), ("Ads as in Europe", "Shows the ad popup", TEAL, MEGAPHONE_D), ("FPS counter", "Top right corner", PURPLE, GAUGE_D) })
            {
                SettingsView.Badge(s, L(1), ry, fill, icon);
                float lh = LH(LabelT), ch = LH(CaptionT), top = ry + (BADGE - lh - ch + 3) / 2 - 1;
                s.Text(label, L(1) + LABEL_X, top, LabelT);
                s.Text(Ellipsize(caption, CaptionT, _colW - LABEL_X - SettingsView.TW - 6), L(1) + LABEL_X + 1, top + lh - 3, CaptionT);
                if (label != "FPS counter") Line(1, ry + 41);
                ry += SWITCH_H;
            }
            // REPLAY & RESET's names
            ry = ROW_Y;
            foreach (var (label, second) in new[] { ("Daily streak (Shop)", null), ("Level road", "Tutorial"), ("Gem jar (Shop)", "Purchases") })
            {
                s.Text(label, L(2) + 2, ry, SubT);
                if (second != null) s.Text(second, L(2) + (_colW + 6) / 2 + 2, ry, SubT);
                ry += 56;
            }
            var nt = _resetNote;
            new TextFlow("A new account: level 1, an empty house, the tutorial from the start. The app restarts.", CaptionT).Draw(s, nt.X - _sx, nt.Y - TOP, nt.W);
            return s.Markup;
        }

        string ChipSvg(Chip c)
        {
            var (b, bg, col) = c.Tone == "gold" ? ("#ffd27a", "#fff6dc", "#b86200") : c.Tone == "violet" ? ("#c9b2ff", "#efe8ff", "#5a22c8")
                : c.Tone == "fire" ? ("#ffb98a", "#fff0e4", "#c2531c") : c.Tone == "step" ? ("#f2c39e", "#fff1e4", "#8a3a0e") : ("#f2c39e", "#fff1e4", "#8a3a0e");
            float w = c.At.W, h = c.At.H;
            var s = new UiSvg(w, h + 2);
            s.Box(0, 2, w, h, new BoxStyle { Radius = h / 2, Background = b });
            s.Box(0, 0, w, h, new BoxStyle { Radius = h / 2, Background = bg, BorderWidth = Bw(2), BorderColor = b });
            if (c.Id == "lvminus") s.Box(w / 2 - 4.5f, h / 2 - 1, 9, 2, new BoxStyle { Background = col });   // (no font here has U+2212)
            else
            {
                var ts = T(Kit.Display, c.Tone == "step" ? 15 : 12.5f, col);
                s.Text(Ellipsize(c.Label, ts, w - 8), 4, (h - LH(ts)) / 2, ts, w - 8, 0.5f);
            }
            return s.Markup;
        }

        // a number box (made again only when its text, focus or caret change)
        void Field(List<ScreenPiece> list, string k, Frame at)
        {
            bool focus = Focused == k, caret = focus && CaretOn;
            string text = TextOf(k), key = text + (focus ? "|f" : "") + (caret ? "|c" : "");
            if (!_fieldSvg.TryGetValue(k, out var made) || made.key != key)
            {
                var s = new UiSvg(at.W, at.H);
                float bw = Bw(focus ? 2.5f : 1.5f);
                s.Box(0, 0, at.W, at.H, new BoxStyle { Radius = 10, Background = "#ffffff", BorderWidth = bw, BorderColor = focus ? "#f2a01e" : "#d8b486" });
                float lh = LH(InputT), ty = (at.H - lh) / 2, tw = W(text, InputT);
                float tx = k == "level" ? (at.W - tw) / 2 : at.W - 10 - tw;
                s.Text(text, tx, ty, InputT);
                if (caret) s.Box(tx + tw + 1, ty, 1.5f, lh, new BoxStyle { Background = INK });
                made = (key, s.Markup);
                _fieldSvg[k] = made;
            }
            list.Add(Piece("field-" + k, made.svg, at.W, at.H, at.X, at.Y, 1, null, 4));
        }

        /// <summary>A red candy button's face at (0, 0), w x h and a lip of 3 (Plaque's build in red); `hot`: brighter
        /// (Settings' DELETE too).</summary>
        internal static void RedButton(UiSvg s, float w, float h, bool hot)
        {
            const float ring = 1.6f, lip = 3, rim = 2.5f, r = 14;
            s.Box(-ring, -ring + lip, w + 2 * ring, h + 2 * ring, new BoxStyle { Radius = r + ring, Background = "#5a1408" });
            s.Box(-ring, -ring, w + 2 * ring, h + 2 * ring, new BoxStyle { Radius = r + ring, Background = "#5a1408" });
            s.Box(0, 0, w, h, new BoxStyle { Radius = r, Gradient = new[] { "#ffd2c4", "#e2523a", "#8e1e0e" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            s.Box(rim, rim, w - 2 * rim, h - 2 * rim, new BoxStyle { Radius = r - rim, Gradient = hot ? new[] { "#ffb09a", "#ff4a2a", "#c41a08" } : new[] { "#ff9c86", "#f0563c", "#c3301c" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(rim, rim, w - 2 * rim, (h - 2 * rim) * 0.46f, new BoxStyle { Radius = r - rim, Gradient = new[] { "rgba(255,255,255,0.45)", "rgba(255,255,255,0)" } });
        }

        // RESET EVERYTHING: a red candy button (Plaque's build in red); asked: "TAP AGAIN TO RESET"
        string ResetSvg(bool armed)
        {
            float w = _reset.W, h = _reset.H;
            var s = new UiSvg(w, h + 3);
            RedButton(s, w, h, armed);
            string label = armed ? "TAP AGAIN TO RESET" : "RESET EVERYTHING";
            float size = 15;
            var (lw, lh) = LetteringSize(label, size);
            while (lw > w - 16 && size > 10) { size -= 0.5f; (lw, lh) = LetteringSize(label, size); }
            Lettering(s, label, "white", size, (w - lw) / 2, (h - lh) / 2);
            return s.Markup;
        }
    }
}
