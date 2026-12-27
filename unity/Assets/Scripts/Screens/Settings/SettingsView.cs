// Settings (src/screens/royal/SettingsRoyal.js's content), redesigned for Unity on 2026-11-28 at the user's ask ("it
// looks strange that everything is just in blocks", "change the background to the wooden background"): the wood page
// (WoodBg) and the header (back orb, "Settings", "Playing as <name>"); one cream sheet (a pearl plaque) holding two
// columns side by side: SOUND (Music, Sound effects) and, when `dev` (the Editor and Development Builds, the user's ask
// of 2026-11-28; since 2026-12-08 also a tester account, or developer mode switched on by tapping the version 7 times),
// DEVELOPER under it (FPS counter: App/FpsCounter; Developer mode: TestWalletView, the user's ask of 2026-12-08 "set my
// gems, coins and my level", through the testWallet function, which still checks the account's tester claim); PROFILE (Nickname: its field and SAVE; Stats; Send
// feedback; Log out; Delete account, 2026-12-27: a box that asks for the word DELETE first). A row: a round candy badge with its icon, the name, then its switch or a chevron; thin lines
// between rows. A whole row is the button: held, it shrinks to 92 % about its middle over a soft highlight (the menu's
// Level crest); a switch row's knob squashes instead. The toast; the feedback box (a modal: CANCEL / SEND); the Test
// wallet (TestWalletView) over it all. In the design's 393-tall units (royal Stage).
// The switches are candy/ToggleSwitch: the knob springs across (friction 6, tension 140), the colours cross-fade, the
// knob squashes while held. Text goes in through the host (Focused / SetText: App/TextEntry on the phone's keyboard).
// Music / Sound effects: OnSound (the host sets Sfx's switches); FPS counter: OnToggleFps (the host sets FpsCounter.On
// from Fps).
// Speed (OPTIMIZATION.md): every piece's markup is made once and kept (the wood, the header, the sheet, the rows, the
// switches' parts, SAVE and its glow); the name field is made again only when its text, focus or caret changes, and the
// stage-scaled markup is cached by piece (Kit.Staged with a cache). A press or a switch only moves and fades pieces.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class SettingsView : IScreenView, IWheel
    {
        public readonly float ScreenW, ScreenH, K, SW, SH = 393;
        /// <summary>The DEVELOPER section (FPS counter, Developer mode) shows: a debug build, a tester account, or developer
        /// mode switched on.</summary>
        public readonly bool Dev;
        /// <summary>The version tapped 7 times (Android's build number): the host switches developer mode on.</summary>
        public Action OnDevMode;
        public Action OnBack, OnLogout, OnReplayTutorial, OnOpenStats, OnToggleFps;
        /// <summary>(2026-12-17) "Developer mode" opens the full-screen page (DevDashboardScreen); unset, the old Test wallet
        /// popup over Settings (Wallet).</summary>
        public Action OnOpenDev;
        public Action<string> OnSaveNickname;
        /// <summary>Sends the feedback; a failed task shows "Could not send. Try again!".</summary>
        public Func<string, System.Threading.Tasks.Task> OnSubmitFeedback;
        /// <summary>Deletes the account for good (the box confirmed). The host leaves Settings once it's done; a failed task
        /// shows in the box.</summary>
        public Func<System.Threading.Tasks.Task> OnDeleteAccount;
        /// <summary>Music / effects switched (the setting to keep).</summary>
        public Action<bool, bool> OnSound;
        public TestWalletView Wallet;   // the Test wallet (null: none; the host makes one in debug builds)
        /// <summary>The app's version (Application.version), shown small under the first list; null: none.</summary>
        public string Version;

        public string Nickname;
        public string Nick { get; private set; }
        public bool Music { get; private set; } = true;
        public bool Effects { get; private set; } = true;
        public bool Fps { get; private set; }
        public string Toast { get; private set; }
        public string Feedback { get; private set; }   // the text while the feedback box is open (null: closed)
        public bool WallOpen { get; private set; }
        /// <summary>The text typed while Delete account's box is open (null: closed); the account being deleted.</summary>
        public string Confirm { get; private set; }
        public bool Deleting { get; private set; }
        /// <summary>The field being typed in: "nick", "feedback", "delete", or a Test wallet field (the host opens the keyboard).</summary>
        public string Focused { get; private set; }
        public bool CaretOn = true;

        readonly Ticker _t;
        readonly Dictionary<string, Toggle> _toggles = new Dictionary<string, Toggle>();
        readonly AnimatedValue _glow = new AnimatedValue(0), _modal = new AnimatedValue(0);

        sealed class Toggle { public AnimatedValue Pos, Press; }

        // ---- the rows and the sections' headings ---------------------------------------------------------------------
        enum Kind { Toggle, Link, Name, Danger }   // (Danger: red, no chevron: Log out, Delete account)
        sealed class Row
        {
            public string Id, Hit, Label, Caption, Icon;
            public string[] Fill;
            public Kind Kind;
            public int Col;
            public float Y;       // its top, from the sheet's (LayoutOnce)
            public bool Last;     // the last of its section (no line under it)
            public string Svg;   // a Link / Danger row's own piece (made once)
        }
        sealed class Heading { public string Text, Note; public int Col; public float Y; }
        readonly List<Row> _rows = new List<Row>();
        readonly List<Heading> _heads = new List<Heading>();
        // each column's headings and rows, top to bottom (one of the two set)
        readonly List<(int col, Heading h, Row r)> _order = new List<(int, Heading, Row)>();

        public SettingsView(string nickname, bool dev, float screenW, float screenH, Ticker ticker, bool music = true, bool effects = true, bool fps = false, bool account = true)
        {
            _t = ticker; Dev = dev; Nickname = nickname; Music = music; Effects = effects; Fps = fps;
            Audio.Snd.Play("popOpen");
            ScreenW = screenW; ScreenH = screenH; K = StageK(screenW, screenH); SW = Math.Max(screenW, screenH) / K;
            Nick = Cut(nickname);
            foreach (var k in new[] { "music", "effects", "fps" }) _toggles[k] = new Toggle { Pos = new AnimatedValue(On(k) ? 1 : 0), Press = new AnimatedValue(0) };
            // Glow: usePingPong(2400, 0.35 → 1): one linear phase read through eased keyframes
            Motion.Phase(_glow, 2400).Start();

            var prev = new Row[2];   // each column's row above (null: a heading)
            void Head(int col, string text, string note = null)
            {
                var h = new Heading { Text = text, Note = note, Col = col };
                _heads.Add(h);
                _order.Add((col, h, null));
                prev[col] = null;
            }
            void Add(int col, string id, Kind kind, string label, string icon, string[] fill, string caption = null)
            {
                string hit = kind == Kind.Toggle ? "toggle-" + id : kind == Kind.Link ? "link-" + id : kind == Kind.Danger ? id : "input";
                var r = new Row { Id = id, Hit = hit, Kind = kind, Label = label, Caption = caption, Icon = icon, Fill = fill, Col = col, Last = true };
                if (prev[col] != null) prev[col].Last = false;
                prev[col] = r;
                _rows.Add(r);
                _order.Add((col, null, r));
            }
            Head(0, "SOUND");
            Add(0, "music", Kind.Toggle, "Music", MUSIC_D, PINK);
            Add(0, "effects", Kind.Toggle, "Sound effects", SPEAKER_D, ORANGE);
            if (dev)
            {
                Head(0, "DEVELOPER", "Testers only");
                Add(0, "fps", Kind.Toggle, "FPS counter", GAUGE_D, PURPLE, "Top right corner");
                Add(0, "wallet", Kind.Link, "Developer mode", WALLET_D, GOLD, "Wallet, level, test switches, reset");
                Add(0, "tutorial", Kind.Link, "Replay tutorial", REPLAY_D, TEAL, "From the start, on the menu");
            }
            Head(1, "PROFILE");
            Add(1, "nick", Kind.Name, "Nickname", USER_D, BLUE);
            Add(1, "stats", Kind.Link, "Stats", STATS_D, GREEN);
            Add(1, "feedback", Kind.Link, "Send feedback", FEEDBACK_D, TEAL);
            Add(1, "logout", Kind.Danger, "Log out", LOGOUT_D, RED);
            if (account) Add(1, "delete", Kind.Danger, "Delete account", TRASH_D, RED);
        }

        static string Cut(string s) { s ??= ""; return s.Length > 10 ? s.Substring(0, 10) : s; }
        bool On(string k) => k == "music" ? Music : k == "effects" ? Effects : Fps;

        // ---- text from the host -------------------------------------------------------------------------------------
        public void SetText(string field, string text)
        {
            if (field == "nick") Nick = Cut(text);
            else if (field == "feedback" && Feedback != null) Feedback = text ?? "";
            else if (field == "delete") { if (Confirm != null && !Deleting) Confirm = text ?? ""; }
            else Wallet?.SetText(field, text);
        }
        public void Blur() => Focused = null;
        public string TextOf(string field) => field == "nick" ? Nick : field == "feedback" ? Feedback : field == "delete" ? Confirm : Wallet?.TextOf(field);

        // ---- what the buttons do --------------------------------------------------------------------------------------
        /// <summary>A toast (the host's: "Developer mode is on!").</summary>
        public void Say(string t) => Flash(t);

        // the version's taps toward developer mode (7, as Android's build number; a pause of 3 s starts again)
        int _devTaps;
        double _devTapAt;
        void VersionTap()
        {
            if (Dev) { Flash("Developer mode is on"); return; }
            double now = _t.Now;
            _devTaps = now - _devTapAt < 3000 ? _devTaps + 1 : 1;
            _devTapAt = now;
            if (_devTaps >= 7) { _devTaps = 0; OnDevMode?.Invoke(); }
            else if (_devTaps >= 3) Flash(7 - _devTaps == 1 ? "1 more tap to developer mode" : $"{7 - _devTaps} more taps to developer mode");
        }

        void Flash(string t)
        {
            Toast = t;
            _t.SetTimeout(() => { if (Toast == t) Toast = null; }, 2200);
        }

        public void Save()
        {
            if (string.IsNullOrWhiteSpace(Nick)) return;
            Focused = null;
            OnSaveNickname?.Invoke(Nick.Trim());
            Nickname = Nick.Trim();
            Flash("Nickname updated!");
        }

        async void Send()
        {
            var t = (Feedback ?? "").Trim();
            if (t.Length == 0) return;
            try
            {
                if (OnSubmitFeedback != null) await OnSubmitFeedback(t);
                CloseFeedback();
                Flash("Thanks for the feedback!");
            }
            catch (Exception) { Flash("Could not send. Try again!"); }
        }

        void OpenFeedback() { Feedback = ""; _modal.SetValue(0); Motion.Timing(_modal, 1, 300, Easing.Ease).Start(); Focused = "feedback"; }
        void CloseFeedback() { Feedback = null; if (Focused == "feedback") Focused = null; }

        // ---- Delete account's box: the word typed, then DELETE ----
        void OpenDelete() { Confirm = ""; _delFailed = false; _modal.SetValue(0); Motion.Timing(_modal, 1, 300, Easing.Ease).Start(); }
        void CloseDelete() { if (Deleting) return; Confirm = null; if (Focused == "delete") Focused = null; }
        bool _delFailed;
        bool Confirmed => string.Equals(Confirm?.Trim(), "DELETE", StringComparison.OrdinalIgnoreCase);

        async void Delete()
        {
            if (!Confirmed || Deleting) return;
            Focused = null;
            _delFailed = false;
            Deleting = true;
            // (done: the box stays as it is, the host is leaving)
            try { if (OnDeleteAccount != null) await OnDeleteAccount(); }
            catch (Exception) { Deleting = false; _delFailed = true; }
        }

        void Switch(string k)
        {
            if (k == "music") Music = !Music; else if (k == "effects") Effects = !Effects; else { Fps = !Fps; OnToggleFps?.Invoke(); }
            if (k != "fps") OnSound?.Invoke(Music, Effects);
            Spring(k);
        }

        void Spring(string k) => Animated.Spring(_toggles[k].Pos, new SpringConfig { ToValue = On(k) ? 1 : 0, Friction = 6, Tension = 140, UseNativeDriver = true }).Start();

        /// <summary>The FPS counter switched elsewhere (the Test wallet's switch): the row's switch follows.</summary>
        public void SetFps(bool on)
        {
            if (on == Fps) return;
            Fps = on;
            Spring("fps");
        }

        /// <summary>Android's back: the delete box (not while it's deleting), the feedback box, then the wallet, then the screen.</summary>
        public void Back()
        {
            if (Confirm != null) CloseDelete();
            else if (Feedback != null) CloseFeedback();
            else if (WallOpen) WallOpen = false;
            else OnBack?.Invoke();
        }

        // ---- layout (the design's units) --------------------------------------------------------------------------------
        static readonly string[] PINK = { "#ffc4dc", "#ff7aac", "#e2477f" }, ORANGE = { "#ffe0a8", "#ffaa44", "#e57812" },
            PURPLE = { "#e2d0ff", "#a982ff", "#7650e0" }, BLUE = { "#c2f0ff", "#4cc6f6", "#1a8cd0" },
            GREEN = { "#d6f8b0", "#80d850", "#44a422" }, TEAL = { "#c4fff2", "#40dac2", "#12a690" },
            GOLD = { "#fff3b0", "#ffd24a", "#f2a01e" }, RED = { "#ffcabc", "#ff7d62", "#d8452e" };
        const string MUSIC_D = "M9 17V5.5l11-2V15 M3 17a3 3 0 1 0 6 0a3 3 0 1 0 -6 0Z M14 15a3 3 0 1 0 6 0a3 3 0 1 0 -6 0Z";
        const string SPEAKER_D = "M3.5 9.5h4l5-4v13l-5-4h-4Z M16 9a4.2 4.2 0 0 1 0 6 M19 6a8.5 8.5 0 0 1 0 12";
        const string GAUGE_D = "M3.6 17.5a9 9 0 1 1 16.8 0 M12 16l4-5.5 M12 16h.01";
        const string USER_D = "M12 11.5a4 4 0 1 0 0-8a4 4 0 0 0 0 8Z M4.5 20.5a7.5 7.5 0 0 1 15 0";
        const string STATS_D = "M5 20V11 M12 20V5 M19 20v-6";
        const string FEEDBACK_D = "M4 5h16v11H8l-4 4Z";
        const string REPLAY_D = "M4 12a8 8 0 1 0 2.4-5.7 M4 4v4h4";
        const string WALLET_D = "M4 7h16v12H4Z M4 7l3-3h10l3 3 M15 13h2";
        const string LOGOUT_D = "M10 4H6a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h4 M15.5 16l4-4-4-4 M19.5 12H9";
        const string TRASH_D = "M4.5 7h15 M9.5 7V4.5h5V7 M6.5 7l1 13h9l1-13 M10.3 11v5.5 M13.7 11v5.5";
        const string CHEVRON_D = "M9 6l6 6-6 6";

        static readonly TextStyle LabelT = T(Display, 17, INK);
        static readonly TextStyle LogoutT = T(Display, 17, "#c8432c");
        static readonly TextStyle CaptionT = T(Body, 11, "#a97b4f");
        static readonly TextStyle VersionT = T(Body, 11, "#c9a47c");
        static readonly TextStyle HeadT = T(Display, 12.5f, "#b8844e", 1.6f);
        static readonly TextStyle NoteT = T(Heavy, 13, CREAM, 0, 0, Outline3(INK, 1.6f));
        static readonly TextStyle InputT = T(Heavy, 15, INK);
        static readonly TextStyle Placeholder = T(Heavy, 15, "#c4a27c");
        static readonly TextStyle ToastT = T(Kit.Display, 14, INK);

        const float PAD = 26, GAP = 44, PAD_TOP = 18, PAD_BOTTOM = 10, HEAD_H = 18, SECTION_GAP = 10, LABEL_X = 50, SAVE_W = 84, FIELD_H = 36;
        internal const float BADGE = 36;
        float _sx, _sy, _sw, _sh, _colW, _rowH;
        readonly float[] _colBottom = new float[2];
        bool _laidOut;

        void LayoutOnce()
        {
            if (_laidOut) return;
            _laidOut = true;
            _sw = Math.Min(SW - 44, 780);
            _sx = (SW - _sw) / 2;
            _colW = (_sw - 2 * PAD - GAP) / 2;
            // centred under the header (its row ends at 58), a little higher than the middle; rows 56 tall, or 50 if
            // the taller column wouldn't fit
            float top = 66, room = SH - 14 - top;
            _rowH = 56;
            if (Measure(_rowH) + PAD_BOTTOM > room) _rowH = 50;
            _sh = Measure(_rowH) + PAD_BOTTOM;
            _sy = top + Math.Max(0, (room - _sh) * 0.45f);
        }

        // puts each heading and row at its y (from the sheet's top) for rows rowH tall; the taller column's bottom
        float Measure(float rowH)
        {
            _colBottom[0] = _colBottom[1] = PAD_TOP;
            bool[] any = { false, false };
            foreach (var (col, h, r) in _order)
            {
                if (h != null)
                {
                    if (any[col]) _colBottom[col] += SECTION_GAP;
                    h.Y = _colBottom[col];
                    _colBottom[col] += HEAD_H + 4;
                }
                else { r.Y = _colBottom[col]; _colBottom[col] += rowH; }
                any[col] = true;
            }
            return Math.Max(_colBottom[0], _colBottom[1]);
        }

        float ColX(int col) => _sx + PAD + col * (_colW + GAP);
        Frame RowBox(Row r) => new Frame(ColX(r.Col), _sy + r.Y, _colW, _rowH);
        Row RowOf(string id) { foreach (var r in _rows) if (r.Id == id) return r; return null; }
        Frame SwitchBox(Row r) { var b = RowBox(r); return new Frame(b.Right - TW, b.Y + (b.H - TH - 3) / 2, TW, TH + 3); }
        Frame FieldBox { get { var b = RowBox(RowOf("nick")); return new Frame(b.X + LABEL_X, b.Y + (b.H - FIELD_H) / 2 - 1.5f, b.W - LABEL_X - 10 - SAVE_W, FIELD_H); } }
        Frame SaveBox { get { var b = RowBox(RowOf("nick")); return new Frame(b.Right - SAVE_W, b.Y + (b.H - FIELD_H) / 2 - 1.5f, SAVE_W, FIELD_H); } }
        Frame ToastBox => new Frame(SW * 0.33f, SH - 54, SW * 0.34f, 34);
        Frame FbBox
        {
            get
            {
                var (lw, lh) = LetteringSize("Feedback", 20);
                float h = 12 + lh + 12 + 110 + 12 + 38 + 16;
                // (an RN Modal: the whole screen, in dp, not the Stage's units)
                return new Frame((ScreenW - 460) / 2, (ScreenH - h) / 2, 460, h);
            }
        }

        // ---- the pointer (screen dp → design units) ----------------------------------------------------------------------
        string _pressed, _downId, _toggleDown;   // drawn held (while the finger stays on it); what the press began on
        public void Down(float sx, float sy)
        {
            float x = sx / K, y = sy / K;
            _lastY = y; _dragged = 0;
            _downId = _pressed = Hit(x, y);
            _toggleDown = null;
            if (_pressed != null && _pressed.StartsWith("toggle-")) { _toggleDown = _pressed; Motion.Timing(_toggles[_pressed.Substring(7)].Press, 1, 90, Motion.OutQuad).Start(); }
            if (_pressed != null && _pressed.StartsWith("w:")) Wallet?.Down(_pressed.Substring(2));
        }
        public void Wheel(float x, float y, float dy) { if (WallOpen && Wallet != null) Wallet.Scroll(dy); }

        float? _lastY;
        float _dragged;
        public void Move(float sx, float sy)
        {
            float x = sx / K, y = sy / K;
            if (_lastY.HasValue && WallOpen && Wallet != null)
            {
                _dragged += Math.Abs(y - _lastY.Value);
                Wallet.Scroll(_lastY.Value - y);
                if (_dragged > 8) _downId = _pressed = null;
            }
            _lastY = y;
            // a button grows back when the finger slides off it (and shrinks again if it comes back)
            if (_downId != null)
            {
                _pressed = Hit(x, y) == _downId ? _downId : null;
                if (_downId.StartsWith("w:")) Wallet?.Hold(_pressed != null, _downId.Substring(2));
            }
            else if (Wallet != null && WallOpen && _dragged > 8) Wallet.Hold(false, null);
        }
        public void Up(float sx, float sy)
        {
            float x = sx / K, y = sy / K;
            _lastY = null;
            var h = Hit(x, y);
            var p = _downId;
            _pressed = _downId = null;
            if (_toggleDown != null) Motion.Timing(_toggles[_toggleDown.Substring(7)].Press, 0, 90, Motion.OutQuad).Start();
            _toggleDown = null;
            if (h == null || h != p) { if (h == null && Focused == "nick") Focused = null; return; }
            Audio.Snd.Play("tap");
            switch (h)
            {
                case "back": OnBack?.Invoke(); break;
                case "input": Focused = "nick"; break;
                case "save": Save(); break;
                case "link-stats": OnOpenStats?.Invoke(); break;
                case "link-feedback": OpenFeedback(); break;
                case "link-tutorial": OnReplayTutorial?.Invoke(); Flash("The tutorial starts on the menu"); break;
                case "link-wallet": if (OnOpenDev != null) OnOpenDev(); else WallOpen = true; break;
                case "version": VersionTap(); break;
                case "logout": OnLogout?.Invoke(); break;
                case "delete": OpenDelete(); break;
                case "del-keep": CloseDelete(); break;
                case "del-go": Delete(); break;
                case "del-input": Focused = "delete"; break;
                case "fb-cancel": CloseFeedback(); break;
                case "fb-send": Send(); break;
                case "fb-input": Focused = "feedback"; break;
                case "wall-close": WallOpen = false; break;
                default:
                    if (h.StartsWith("toggle-")) Switch(h.Substring(7));
                    else if (h.StartsWith("w:")) { var r = Wallet?.Tap(h.Substring(2)); if (r != null) Focused = r; }
                    break;
            }
            if (h != "input" && h != "fb-input" && !(h.StartsWith("w:") && Focused != null && Focused.StartsWith("w")) && Focused == "nick") Focused = null;
        }

        string Hit(float x, float y)
        {
            bool In(Frame r, float slop = 0) => x >= r.X - slop && x < r.Right + slop && y >= r.Y - slop && y < r.Bottom + slop;
            if (Confirm != null)
            {
                var (_, input, keep, go) = DelParts();
                if (Deleting) return "del";
                if (In(keep, 4)) return "del-keep";
                if (In(go, 4)) return "del-go";
                if (In(input, 4)) return "del-input";
                return "del";
            }
            if (Feedback != null)
            {
                var b = FbBox;
                x *= K; y *= K;
                var (cancel, send, input) = FbParts(b);
                if (In(cancel)) return "fb-cancel";
                if (In(send)) return "fb-send";
                if (In(input)) return "fb-input";
                return "fb";
            }
            if (WallOpen && Wallet != null)
            {
                var wf = WallBox;
                if (In(new Frame(SW / 2 + 196, 18, 34, 34), 8)) return "wall-close";
                if (In(wf) && Wallet != null) { var w = Wallet.Hit(x - wf.X, y - wf.Y); return w != null ? "w:" + w : "wall"; }
                return "wall";
            }
            if (In(new Frame(16, 15, 40, 40), 8)) return "back";
            LayoutOnce();
            if (In(SaveBox, 4)) return "save";
            foreach (var r in _rows)
            {
                if (!In(RowBox(r))) continue;
                if (r.Kind == Kind.Name) return In(FieldBox, 6) ? "input" : null;
                return r.Hit;
            }
            if (!string.IsNullOrEmpty(Version))
            {
                var (vc, vy) = VersionAt();
                if (In(new Frame(ColX(vc), _sy + vy, _colW, LH(VersionT)), 8)) return "version";
            }
            return null;
        }

        Frame WallBox => new Frame((SW - 420) / 2, (SH - 330) / 2, 420, 330);

        (Frame cancel, Frame send, Frame input) FbParts(Frame b)
        {
            var (_, lh) = LetteringSize("Feedback", 20);
            float iy = b.Y + 12 + lh + 12;
            float by = iy + 110 + 12;
            float bx = b.X + (b.W - 256) / 2;
            return (new Frame(bx, by, 120, 38), new Frame(bx + 136, by, 120, 38), new Frame(b.X + 18, iy, b.W - 36, 110));
        }

        // ---- the pieces --------------------------------------------------------------------------------------------------
        string _wood, _title, _note, _noteFor, _sheet, _hl, _save, _saveGlow, _toast, _toastFor, _field;
        float _titleW, _titleH, _noteW, _noteH;
        string _fieldNick; bool _fieldFocus, _fieldCaret;
        readonly Dictionary<string, (string src, string svg)> _staged = new Dictionary<string, (string, string)>();

        public List<ScreenPiece> Pieces()
        {
            LayoutOnce();
            var list = new List<ScreenPiece>(40);
            _wood ??= WoodBg(SW, SH);
            list.Add(Piece("bg", _wood, SW, SH, 0, 0, 1, null, 0));
            Header(list);
            _sheet ??= SheetSvg();
            list.Add(Piece("sheet", _sheet, _sw, _sh, _sx, _sy, 1, null, 8));
            foreach (var r in _rows)
            {
                var b = RowBox(r);
                bool held = _pressed == r.Hit && r.Kind != Kind.Name;
                if (held)
                {
                    // the soft highlight under the held row (shrinking with it)
                    _hl ??= new UiSvg(_colW + 16, _rowH - 6).Box(0, 0, _colW + 16, _rowH - 6, new BoxStyle { Radius = 16, Background = "rgba(196,136,74,0.16)" }).Markup;
                    list.Add(Piece("row-hl", _hl, _colW + 16, _rowH - 6, b.X - 8, b.Y + 3, 1, Shrink(true, (_colW + 16) / 2, (_rowH - 6) / 2), 2));
                }
                if (r.Kind == Kind.Link || r.Kind == Kind.Danger)
                {
                    r.Svg ??= RowSvg(r, true);
                    list.Add(Piece("row-" + r.Id, r.Svg, b.W, b.H, b.X, b.Y, 1, Shrink(held, b.W / 2, b.H / 2), 4));
                }
                else if (r.Kind == Kind.Toggle) ToggleSwitch(list, r.Id, SwitchBox(r));
            }
            Field(list, FieldBox);
            SaveBtn(list, SaveBox);
            if (WallOpen && Wallet != null) WallPieces(list);
            if (Toast != null)
            {
                var tb = ToastBox;
                if (_toastFor != Toast)
                {
                    _toastFor = Toast;
                    var s = new UiSvg(tb.W, tb.H);
                    Plaque(s, 0, 0, tb.W, tb.H, "gold");
                    s.Text(Toast, 0, (tb.H - LH(ToastT)) / 2, ToastT, tb.W, 0.5f);
                    _toast = s.Markup;
                }
                list.Add(Piece("toast", _toast, tb.W, tb.H, tb.X, tb.Y));
            }
            if (Confirm != null) DeletePieces(list);
            Staged(list, K, _staged);
            if (Feedback != null) FeedbackPieces(list);
            return list;
        }

        /// <summary>A held button shrinks to 92 % about its middle (cx, cy in the piece's own units), as the menu's Level
        /// crest does.</summary>
        static Affine Shrink(bool held, double cx, double cy) =>
            held ? Affine.Translate(cx, cy) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-cx, -cy) : Affine.Identity;

        // the back orb, "Settings" and "Playing as <name>" (StatsView.Header's places, made once; the note outlined in
        // ink to read on the wood)
        void Header(List<ScreenPiece> list)
        {
            list.Add(Piece("orb-back", Xml("orb-back"), 40, 40, 16, 15, 1, _pressed == "back" ? About(40, 40, Affine.ScaleBy(0.92, 0.92)) : (Affine?)null));
            if (_title == null)
            {
                (_titleW, _titleH) = LetteringSize("Settings", 30);
                var s = new UiSvg(_titleW, _titleH);
                Lettering(s, "Settings", "gold", 30, 0, 0);
                _title = s.Markup;
            }
            list.Add(Piece("title", _title, _titleW, _titleH, 16 + 40 + 12, 12 + (46 - _titleH) / 2));
            if (string.IsNullOrEmpty(Nickname)) return;
            if (_noteFor != Nickname)
            {
                _noteFor = Nickname;
                var tb = TextBox("Playing as " + Nickname, NoteT);
                _note = tb.Markup; _noteW = tb.W; _noteH = tb.H;
            }
            list.Add(Piece("note", _note, _noteW, _noteH, 16 + 40 + 12 + _titleW + 12, 12 + (46 - _noteH) / 2 + 1, 1, null, 4));
        }

        // the cream sheet: the plaque, the sections' headings, the line between the columns, the lines between rows, and
        // the rows that don't move (the switches' badges and names, the nickname's badge), the version under the shorter
        // column
        string SheetSvg()
        {
            var s = new UiSvg(_sw, _sh);
            // (a pearl plaque's ink ring, lip and tan rim, with a clean cream face: no shade at its foot)
            const float R = 26, RING = 2, LIP = 5, RIM = 4;
            s.Box(-RING, -RING + LIP, _sw + 2 * RING, _sh + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(-RING, -RING, _sw + 2 * RING, _sh + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(0, 0, _sw, _sh, new BoxStyle { Radius = R, Gradient = new[] { "#ffeccb", "#e2ab6c", "#b9783c" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(RIM, RIM, _sw - 2 * RIM, _sh - 2 * RIM, new BoxStyle { Radius = R - RIM, Gradient = new[] { "#fffdf6", "#fff5e2", "#fbe8c8" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            foreach (var h in _heads)
            {
                float hx = PAD + h.Col * (_colW + GAP) + 2;
                s.Text(h.Text, hx, h.Y, HeadT);
                if (h.Note != null) s.Text(h.Note, hx + W(h.Text, HeadT) + 10, h.Y + (LH(HeadT) - LH(CaptionT)) / 2 + 0.5f, CaptionT);
            }
            float lineX = PAD + _colW + GAP / 2 - 1;
            s.Box(lineX, PAD_TOP + 2, 2, _sh - PAD_TOP - 2 - 18, new BoxStyle { Radius = 1, Background = "rgba(170,112,56,0.16)" });
            foreach (var r in _rows)
            {
                float x = PAD + r.Col * (_colW + GAP), y = r.Y;
                if (!r.Last) s.Box(x + LABEL_X, y + _rowH - 1, _colW - LABEL_X, 1.5f, new BoxStyle { Background = "rgba(170,112,56,0.2)" });
                if (r.Kind == Kind.Toggle || r.Kind == Kind.Name)
                {
                    s.Open($"transform=\"translate({F(x)} {F(y)})\"");
                    RowContent(s, r, false);
                    s.Close();
                }
            }
            if (!string.IsNullOrEmpty(Version))
            {
                var vt = "Version " + Version;
                var (col, vy) = VersionAt();
                s.Text(vt, PAD + col * (_colW + GAP), vy, VersionT, _colW, 0.5f);
            }
            return s.Markup;
        }

        // the version line: under the shorter column (its top, from the sheet's)
        (int col, float y) VersionAt()
        {
            int col = _colBottom[0] <= _colBottom[1] ? 0 : 1;
            float bottom = _colBottom[col], vh = LH(VersionT), vy = _sh - PAD_BOTTOM - 10 - vh;
            if (vy < bottom + 2) vy = bottom + (_sh - PAD_BOTTOM - bottom - vh) / 2;
            return (col, vy);
        }

        string RowSvg(Row r, bool chevron)
        {
            var s = new UiSvg(_colW, _rowH);
            RowContent(s, r, chevron && r.Kind == Kind.Link);
            return s.Markup;
        }

        // a row's badge, name (and caption) and, for a link, its chevron, in the row's own box (colW x rowH)
        void RowContent(UiSvg s, Row r, bool chevron)
        {
            Badge(s, 0, (_rowH - BADGE) / 2 - 1, r.Fill, r.Icon);
            if (r.Kind == Kind.Name) return;
            var lt = r.Kind == Kind.Danger ? LogoutT : LabelT;
            float lh = LH(lt);
            if (r.Caption != null)
            {
                float ch = LH(CaptionT), top = (_rowH - lh - ch + 3) / 2 - 1;
                s.Text(r.Label, LABEL_X, top, lt);
                s.Text(r.Caption, LABEL_X + 1, top + lh - 3, CaptionT);
            }
            else s.Text(r.Label, LABEL_X, (_rowH - lh) / 2 - 1, lt);
            if (chevron) Icon(s, CHEVRON_D, _colW - 20, (_rowH - 20) / 2 - 1, 20, "#c9955c", 2.8f, false);
        }

        /// <summary>A round candy badge (BADGE across) with a white stroke icon: the ink ring and lip, a white rim, the
        /// colour's gradient, a shine.</summary>
        internal static void Badge(UiSvg s, float x, float y, string[] fill, string d)
        {
            float r = BADGE / 2;
            s.Box(x, y + 2.5f, BADGE, BADGE, new BoxStyle { Radius = r, Background = INK });
            s.Box(x, y, BADGE, BADGE, new BoxStyle { Radius = r, Background = INK });
            s.Box(x + 1.6f, y + 1.6f, BADGE - 3.2f, BADGE - 3.2f, new BoxStyle { Radius = r - 1.6f, Background = "#ffffff" });
            s.Box(x + 3.4f, y + 3.4f, BADGE - 6.8f, BADGE - 6.8f, new BoxStyle { Radius = r - 3.4f, Gradient = fill, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(x + 9, y + 5.5f, BADGE - 18, 7, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.5)" });
            Icon(s, d, x + 8, y + 8, 20, "#ffffff", 2.5f);
        }

        // the name field (made again only when its text, focus or caret change)
        void Field(List<ScreenPiece> list, Frame at)
        {
            bool focus = Focused == "nick", caret = focus && CaretOn;
            if (_field == null || _fieldNick != Nick || _fieldFocus != focus || _fieldCaret != caret)
            {
                _fieldNick = Nick; _fieldFocus = focus; _fieldCaret = caret;
                var s = new UiSvg(at.W, at.H);
                float bw = Bw(focus ? 2.5f : 1.5f);
                s.Box(0, 0, at.W, at.H, new BoxStyle { Radius = 12, Background = "#f6e4c6", BorderWidth = bw, BorderColor = focus ? "#f2a01e" : "#d8b486" });
                s.Box(bw, bw, at.W - 2 * bw, 4, new BoxStyle { Radius = 2, Background = "rgba(150,96,44,0.12)" });
                float lh = LH(InputT), ty = (at.H - lh) / 2;
                if (string.IsNullOrEmpty(Nick)) s.Text("Your name", 12 + bw, ty, Placeholder);
                else s.Text(Nick, 12 + bw, ty, InputT);
                if (caret) s.Box(12 + bw + W(Nick ?? "", InputT), ty, 1.5f, lh, new BoxStyle { Background = INK });
                _field = s.Markup;
            }
            list.Add(Piece("input", _field, at.W, at.H, at.X, at.Y, 1, null, 4));
        }

        // SAVE (gold): its glow pulses while the name differs from the saved one
        void SaveBtn(List<ScreenPiece> list, Frame at)
        {
            bool held = _pressed == "save";
            var nick = Nick?.Trim();
            if (!string.IsNullOrEmpty(nick) && nick != Nickname)
            {
                _saveGlow ??= Glow(at.W, at.H, 12, 9);
                float op = (float)(0.35 + 0.65 * Motion.UpDown(_glow.GetValue()));
                list.Add(Piece("save-glow", _saveGlow, at.W + 18, at.H + 18, at.X - 9, at.Y - 9, op, Shrink(held, 9 + at.W / 2, 9 + (at.H + 3) / 2), 0));
            }
            if (_save == null)
            {
                var s = new UiSvg(at.W, at.H);
                Plaque(s, 0, 0, at.W, at.H, "gold", 12);
                var (lw, lh) = LetteringSize("SAVE", 15);
                Lettering(s, "SAVE", "whiteB", 15, (at.W - lw) / 2, (at.H - lh) / 2);
                _save = s.Markup;
            }
            list.Add(Piece("save", _save, at.W, at.H, at.X, at.Y, 1, Shrink(held, at.W / 2, (at.H + 3) / 2), 8));
        }

        void Btn(List<ScreenPiece> list, string id, string label, string variant, float size, Frame at, float radius)
        {
            var s = new UiSvg(at.W, at.H);
            Plaque(s, 0, 0, at.W, at.H, variant, radius);
            var (lw, lh) = LetteringSize(label, size);
            Lettering(s, label, variant == "gold" ? "whiteB" : "white", size, (at.W - lw) / 2, (at.H - lh) / 2);
            list.Add(Piece(id, s, at.X, at.Y, 1, Shrink(_pressed == id, at.W / 2, (at.H + 3) / 2), 8));
        }

        // candy/ToggleSwitch.js: 58 x 30 (+ 3 lip), the ring crossfading OFF → ON, the face's two gradients and captions
        // crossfading, the shine, the knob sliding across (and squashing while held)
        internal const float TW = 58, TH = 30;
        const float KNOB = TH - (2 + 2.5f) * 2 - 4, TRAVEL = TW - (2 + 2.5f) * 2 - KNOB - 4;
        static string _tOff, _tOn, _tLipOff, _tLipOn, _tShine, _tKnob;

        void ToggleSwitch(List<ScreenPiece> list, string k, Frame at)
        {
            var tg = _toggles[k];
            TogglePieces(list, k, at, tg.Pos.GetValue(), tg.Press.GetValue());
        }

        /// <summary>The switch's pieces at `at` (TW x TH + 3): `pos` 0 off .. 1 on, `press` 0 .. 1 held (the Developer mode
        /// page's switches too).</summary>
        internal static void TogglePieces(List<ScreenPiece> list, string k, Frame at, double pos, double press)
        {
            float onOp = (float)Math.Max(0, Math.Min(1, pos)), offOp = 1 - onOp;
            _tLipOff ??= new UiSvg(TW, TH + 3).Box(0, 0, TW, TH + 3, new BoxStyle { Radius = TH / 2 + 1.5f, Background = INK }).Markup;
            _tLipOn ??= new UiSvg(TW, TH + 3).Box(0, 0, TW, TH + 3, new BoxStyle { Radius = TH / 2 + 1.5f, Background = "#0b6f68" }).Markup;
            _tOff ??= ToggleFace(false);
            _tOn ??= ToggleFace(true);
            float rimB = Bw(2.5f), px = 2 + rimB, pw = TW - 2 * px, ph = TH - 2 * px;
            _tShine ??= ShineOnly(px, pw, ph);
            _tKnob ??= Knob();
            list.Add(Piece("tg-lipoff-" + k, _tLipOff, TW, TH + 3, at.X, at.Y, offOp));
            list.Add(Piece("tg-lipon-" + k, _tLipOn, TW, TH + 3, at.X, at.Y, onOp));
            list.Add(Piece("tg-off-" + k, _tOff, TW, TH, at.X, at.Y, offOp, null, 2));
            list.Add(Piece("tg-on-" + k, _tOn, TW, TH, at.X, at.Y, onOp, null, 2));
            list.Add(Piece("tg-shine-" + k, _tShine, TW, TH, at.X, at.Y, 1, null, 0));
            var m = Affine.Translate(px + 2 + TRAVEL * pos, px + 2) * About(KNOB, KNOB, Affine.ScaleBy(1 + 0.18 * press, 1 - 0.14 * press));
            list.Add(Piece("tg-knob-" + k, _tKnob, KNOB, KNOB + 1.5f, at.X, at.Y, 1, m, 2));
        }

        static string ToggleFace(bool on)
        {
            var colors = on ? new[] { "#c8fff4", "#4fe6cf", "#14b3a0" } : new[] { "#efe6dc", "#d6c2a8", "#b39878" };
            string ring = on ? "#0b6f68" : INK;
            var s = new UiSvg(TW, TH);
            float rimB = Bw(2.5f);
            // the rim's white border (2 in from the ring) and, inside it, the gradient and the caption
            s.Box(2, 2, TW - 4, TH - 4, new BoxStyle { Radius = TH / 2, BorderWidth = rimB, BorderColor = "#ffffff" });
            float px = 2 + rimB, pw = TW - 2 * px, ph = TH - 2 * px;
            s.Box(px, px, pw, ph, new BoxStyle { Radius = TH / 2 - rimB, Gradient = colors, GradientStops = new[] { 0f, 0.55f, 1 } });
            var cap = T(Kit.Display, 10, "#ffffff", 0.6f, TH - (2 + 2.5f) * 2, Outline3(ring, 1.5f));
            string text = on ? "ON" : "OFF";
            float x = on ? px + 7 : px + pw - 6 - W(text, cap);
            s.Text(text, x, px, cap);
            return s.Markup;
        }

        static string ShineOnly(float px, float pw, float ph)
        {
            var s = new UiSvg(TW, TH);
            Shine(s, px, px, pw, ph, 0, 0.44f, 999, TH / 2 - (px - 2));
            return s.Markup;
        }

        static string Knob()
        {
            var s = new UiSvg(KNOB, KNOB + 1.5f);
            s.Box(0, 1.5f, KNOB, KNOB, new BoxStyle { Radius = KNOB / 2, Background = "rgba(69,24,154,0.35)" });
            s.Box(0, 0, KNOB, KNOB, new BoxStyle { Radius = KNOB / 2, Gradient = new[] { "#ffffff", "#fff6ea", "#f0dcc0" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(KNOB * 0.18f, KNOB * 0.12f, KNOB * 0.42f, KNOB * 0.32f, new BoxStyle { Radius = 999, Background = "rgba(255,255,255,0.95)" });
            return s.Markup;
        }

        void FeedbackPieces(List<ScreenPiece> list)
        {
            float op = (float)_modal.GetValue();
            list.Add(Piece("fb-scrim", new UiSvg(ScreenW, ScreenH).Box(0, 0, ScreenW, ScreenH, new BoxStyle { Background = "rgba(40,20,8,0.55)" }), 0, 0, op, null, 0));
            var b = FbBox;
            var s = new UiSvg(b.W, b.H);
            Plaque(s, 0, 0, b.W, b.H, "vel", 22, 3.5f, 2, 4);
            var (lw, lh) = LetteringSize("Feedback", 20);
            Lettering(s, "Feedback", "gold", 20, (b.W - lw) / 2, 12);
            var (cancel, send, input) = FbParts(b);
            float ix = input.X - b.X, iy = input.Y - b.Y;
            s.Box(ix, iy, input.W, input.H, new BoxStyle { Radius = 14, Background = "rgba(60,30,10,0.4)", BorderWidth = Bw(1.5f), BorderColor = "rgba(255,236,170,0.55)" });
            var ft = T(Body, 14, "#ffffff");
            float bw = Bw(1.5f);
            if (string.IsNullOrEmpty(Feedback)) s.Text("Tell us what you think...", ix + 12 + bw, iy + 12 + bw, T(Body, 14, "#e8c9a0"));
            else new Ui.Screens.TextFlow(Feedback, ft).Draw(s, ix + 12 + bw, iy + 12 + bw, input.W - 24 - 2 * bw);
            list.Add(Piece("fb", s, b.X, b.Y, op, null, 8));
            int n = list.Count;
            Btn(list, "fb-cancel", "CANCEL", "vel", 15, cancel, 12);
            Btn(list, "fb-send", "SEND", "gold", 15, send, 12);
            for (int i = n; i < list.Count; i++) list[i].Opacity *= op;
        }

        // Delete account's box (the Stage's units): what it costs, the word to type, KEEP IT / DELETE. Each piece's markup is
        // kept and made again only when what it shows changes; the fade is their opacity (OPTIMIZATION.md)
        const string DEL_TITLE = "Delete account?";
        const string DEL_TEXT = "Your squad, house, coins, gems, levels and everything you bought will be gone for good. You can't get them back.";
        const float DEL_W = 460, DEL_PAD = 24, DEL_FIELD_W = 220;
        static readonly TextStyle DelT = T(Body, 15, "#ffffff"), DelNoteT = T(Heavy, 14, "#ffe9b8"), DelInputT = T(Heavy, 17, "#ffffff"), DelHintT = T(Heavy, 17, "rgba(255,236,200,0.4)");
        string _delBox, _delNote, _delNoteFor, _delField, _delKeep, _delGo;
        (string text, bool focus, bool caret) _delFieldFor;
        Ui.Screens.TextFlow _delFlow;
        float _delTextH;

        // the box, the field, the two buttons (and the note's top is the field's less its line)
        (Frame box, Frame input, Frame keep, Frame go) DelParts()
        {
            if (_delFlow == null)
            {
                _delFlow = new Ui.Screens.TextFlow(DEL_TEXT, DelT, 0.5f);
                _delTextH = _delFlow.Measure(DEL_W - 2 * DEL_PAD).h;
            }
            var (_, th) = LetteringSize(DEL_TITLE, 22);
            float h = 14 + th + 10 + _delTextH + 12 + LH(DelNoteT) + 6 + 38 + 16 + 40 + 20;
            var b = new Frame((SW - DEL_W) / 2, (SH - h) / 2, DEL_W, h);
            float by = b.Bottom - 20 - 40;
            return (b, new Frame(b.X + (DEL_W - DEL_FIELD_W) / 2, by - 16 - 38, DEL_FIELD_W, 38), new Frame(SW / 2 - 8 - 150, by, 150, 40), new Frame(SW / 2 + 8, by, 150, 40));
        }

        void DeletePieces(List<ScreenPiece> list)
        {
            float op = (float)_modal.GetValue();
            var (b, input, keep, go) = DelParts();
            list.Add(new ScreenPiece { Id = "del-scrim", Solid = "rgba(40,20,8,0.6)", W = SW, H = SH, Margin = 0, Opacity = op });
            if (_delBox == null)
            {
                var s = new UiSvg(b.W, b.H);
                Plaque(s, 0, 0, b.W, b.H, "vel", 22, 3.5f, 2, 4);
                var (tw, th) = LetteringSize(DEL_TITLE, 22);
                Lettering(s, DEL_TITLE, "gold", 22, (b.W - tw) / 2, 14);
                _delFlow.Draw(s, DEL_PAD, 14 + th + 10, b.W - 2 * DEL_PAD);
                _delBox = s.Markup;
            }
            list.Add(Piece("del", _delBox, b.W, b.H, b.X, b.Y, op, null, 8));
            string note = Deleting ? "Deleting your account..." : _delFailed ? "That didn't work. Check your internet and try again." : "Type DELETE to confirm";
            float nh = LH(DelNoteT);
            if (_delNoteFor != note)
            {
                _delNoteFor = note;
                var s = new UiSvg(b.W, nh);
                s.Text(note, 0, 0, DelNoteT, b.W, 0.5f);
                _delNote = s.Markup;
            }
            list.Add(Piece("del-note", _delNote, b.W, nh, b.X, input.Y - 6 - nh, op, null, 2));
            bool focus = Focused == "delete", caret = focus && CaretOn;
            if (_delField == null || _delFieldFor != (Confirm, focus, caret))
            {
                _delFieldFor = (Confirm, focus, caret);
                var s = new UiSvg(input.W, input.H);
                s.Box(0, 0, input.W, input.H, new BoxStyle { Radius = 12, Background = "rgba(60,30,10,0.4)", BorderWidth = Bw(focus ? 2.5f : 1.5f), BorderColor = focus ? "#ffd24a" : "rgba(255,236,170,0.55)" });
                float lh = LH(DelInputT), ty = (input.H - lh) / 2;
                if (Confirm.Length > 0) s.Text(Confirm, 0, ty, DelInputT, input.W, 0.5f);
                else if (!focus) s.Text("DELETE", 0, ty, DelHintT, input.W, 0.5f);
                if (caret) s.Box((input.W + W(Confirm, DelInputT)) / 2 + 1, ty, 1.5f, lh, new BoxStyle { Background = "#ffffff" });
                _delField = s.Markup;
            }
            list.Add(Piece("del-input", _delField, input.W, input.H, input.X, input.Y, Deleting ? op * 0.5f : op, null, 4));
            _delKeep ??= DelBtn("KEEP IT", keep, false);
            _delGo ??= DelBtn("DELETE", go, true);
            list.Add(Piece("del-keep", _delKeep, keep.W, keep.H + 3, keep.X, keep.Y, Deleting ? op * 0.5f : op, Shrink(_pressed == "del-keep", keep.W / 2, keep.H / 2), 8));
            list.Add(Piece("del-go", _delGo, go.W, go.H + 3, go.X, go.Y, Confirmed && !Deleting ? op : op * 0.5f, Shrink(_pressed == "del-go" && Confirmed, go.W / 2, go.H / 2), 8));
        }

        // (red: RESET EVERYTHING's button, DevDashboardView)
        static string DelBtn(string label, Frame at, bool red)
        {
            var s = new UiSvg(at.W, at.H + 3);
            if (red) DevDashboardView.RedButton(s, at.W, at.H, false);
            else Plaque(s, 0, 0, at.W, at.H, "gold", 14);
            var (lw, lh) = LetteringSize(label, 16);
            Lettering(s, label, red ? "white" : "whiteB", 16, (at.W - lw) / 2, (at.H - lh) / 2);
            return s.Markup;
        }

        void WallPieces(List<ScreenPiece> list)
        {
            list.Add(Piece("wall-scrim", new UiSvg(SW, SH).Box(0, 0, SW, SH, new BoxStyle { Background = "rgba(40,20,8,0.55)" }), 0, 0, 1, null, 0));
            var wb = WallBox;
            var s = new UiSvg(wb.W, wb.H);
            Plaque(s, 0, 0, wb.W, wb.H, "pearl", 22, 3.5f, 2, 4);
            list.Add(Piece("wall", s, wb.X, wb.Y, 1, null, 8));
            if (Wallet != null)
                foreach (var p in Wallet.Pieces(Focused, CaretOn))
                {
                    p.Transform = Affine.Translate(wb.X, wb.Y) * p.Transform;
                    list.Add(p);
                }
            list.Add(Piece("orb-close34", Xml("orb-close34"), 34, 34, SW / 2 + 196, 18, 1, Shrink(_pressed == "wall-close", 17, 17)));
        }
    }
}
