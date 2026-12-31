// Invite friends (2026-12-31, the user: "a feature where users can share the game with others, and then they receive a
// prize ... let's say special, like they receive epic chest"): the menu's gift orb opens it. The wood page and the cream
// sheet, as Settings. Left: the player's own code (a tap copies it) and SHARE (the phone's share sheet: the host);
// under it, for a new player, the field for a friend's code, else how it works in three lines. Right: the prizes, a
// card each (1, 3, 5 and 10 friends), CLAIM once enough friends got to the level, and how many friends there are.
//   What there is to show comes from the `invite` Cloud Function (functions/invites.js statusOf): SetStatus. Its numbers
// only, no friend's name. OnShare / OnCopy / OnUse / OnClaim are the host's (InviteScreen).
// Speed (OPTIMIZATION.md): every piece's markup is made once and kept by what it says (Art, Kit.Staged with a
// cache) and the pieces are used again: a still frame makes no garbage (screens-test alloc). A press only shrinks a piece, a glow only fades. Design units: 393 tall (royal Stage; a tablet has more).
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class InviteView : IScreenView
    {
        /// <summary>A prize: a chest (Size) or Amount coins / gems.</summary>
        public sealed class Prize
        {
            public string Kind, Size;
            public double Amount;

            public static Prize From(object o)
            {
                var m = Prof.Map(o);
                var k = Prof.Str(Prof.Get(m, "k"));
                return k == null ? null : new Prize { Kind = k, Size = Prof.Str(Prof.Get(m, "t")), Amount = Prof.Num(Prof.Get(m, "x")) };
            }

            /// <summary>"Epic chest", "500 gems".</summary>
            public string Name => Kind == "chest" ? char.ToUpperInvariant(Size[0]) + Size.Substring(1) + " chest" : Amount.ToString("#,##0", System.Globalization.CultureInfo.InvariantCulture) + " " + Kind;
        }

        sealed class Step { public int N; public Prize Prize; public bool Got; public string Hit; public Art Card, Btn, Glow; }

        public Action OnBack;
        /// <summary>The share sheet with this message; false when there's none (the message was copied instead).</summary>
        public Func<string, bool> OnShare;
        public Action<string> OnCopy;
        /// <summary>Ask the server again (the screen had no connection).</summary>
        public Action OnRetry;
        /// <summary>A friend's code sent / the prize for n friends claimed.</summary>
        public Action<string> OnUse;
        public Action<int> OnClaim;

        public string Focused { get; private set; }
        public bool CaretOn = true;
        public string Typed { get; private set; } = "";
        public string Toast { get; private set; }
        /// <summary>A call is on its way: the buttons wait for it.</summary>
        public bool Busy;

        readonly float _k, _sw, _sh;
        readonly Ticker _t;
        readonly string _chestGroup;
        readonly AnimatedValue _glow = new AnimatedValue(0);
        readonly Dictionary<string, (string src, string svg)> _staged = new Dictionary<string, (string, string)>();

        // what the server said (null code: not in yet)
        bool _loaded, _failed, _off, _invited, _canEnter;
        string _code, _link = "";
        int _level = 5, _joined, _ready;
        Prize _gift = new Prize { Kind = "chest", Size = "rare" };
        string _giftName = "Rare chest";
        readonly List<Step> _steps = new List<Step>();

        /// <summary>`chestGroup`: the group whose chests the cards show (today's first, as the server gives).</summary>
        public InviteView(float screenW, float screenH, Ticker ticker, string chestGroup)
        {
            _t = ticker; _chestGroup = chestGroup;
            // (a tablet, 4:3: everything smaller, so the four prizes and the code fit side by side)
            _sw = Math.Max(screenW, screenH); _sh = Math.Min(screenW, screenH);
            _k = Math.Min(StageK(screenW, screenH), _sw / MIN_W);
            _sw /= _k; _sh /= _k;
            Audio.Snd.Play("popOpen");
            Motion.Phase(_glow, 2400).Start();
            // (until the server answers: the prizes as they are by default, functions/invites.js DEFAULT_INVITE)
            AddStep(1, new Prize { Kind = "chest", Size = "epic" }, false);
            AddStep(3, new Prize { Kind = "gems", Amount = 500 }, false);
            AddStep(5, new Prize { Kind = "chest", Size = "legendary" }, false);
            AddStep(10, new Prize { Kind = "gems", Amount = 1500 }, false);
        }

        void AddStep(int n, Prize p, bool got) => _steps.Add(new Step { N = n, Prize = p, Got = got, Hit = "claim-" + n, Card = new Art("card-" + n), Btn = new Art("claim-" + n), Glow = new Art("claim-glow-" + n) });

        /// <summary>The server's answer (statusOf).</summary>
        public void SetStatus(IDictionary<string, object> s)
        {
            if (s == null) return;
            _loaded = true; _failed = false;
            _off = Prof.Get(s, "on") is bool on && !on;
            _code = Prof.Str(Prof.Get(s, "code"));
            _link = Prof.Str(Prof.Get(s, "link")) ?? "";
            _level = (int)Prof.Num(Prof.Get(s, "level"), 5);
            _joined = (int)Prof.Num(Prof.Get(s, "joined"));
            _ready = (int)Prof.Num(Prof.Get(s, "ready"));
            _gift = Prize.From(Prof.Get(s, "gift")); _giftName = _gift?.Name ?? "";
            _invited = Prof.Get(s, "invited") is bool i && i;
            _canEnter = Prof.Get(s, "canEnter") is bool c && c;
            var steps = Prof.List(Prof.Get(s, "steps"));
            if (steps != null && steps.Count > 0)
            {
                _steps.Clear();
                foreach (var o in steps)
                {
                    var p = Prize.From(o);
                    if (p != null) AddStep((int)Prof.Num(Prof.Get(Prof.Map(o), "n")), p, Prof.Get(Prof.Map(o), "got") is bool g && g);
                }
            }
            if (!_canEnter) { Typed = ""; Focused = null; }
        }

        /// <summary>No answer (no connection).</summary>
        public void Failed() { if (!_loaded) _failed = true; }

        /// <summary>What a rule's code (functions/invites.js) says to the player.</summary>
        public static string Words(string error)
        {
            switch (error)
            {
                case "invite_bad_code": return "That code isn't right. Check it!";
                case "invite_own_code": return "That's your own code!";
                case "invite_used": return "You already used a friend's code";
                case "invite_too_late": return "Codes are for new players only";
                case "invite_each_other": return "You invited this friend!";
                case "invite_off": return "Invites are closed right now";
                case "need_friends": return "Not enough friends yet";
                case "claimed": return "You already have this prize";
                default: return "No connection. Try again!";
            }
        }

        /// <summary>The message that goes out with SHARE.</summary>
        public string Message => "Come play Squish Squad with me! My invite code is " + _code
            + (_gift != null ? " (type it in Invite friends and get " + (_gift.Kind == "chest" ? "a " : "") + _gift.Name + ")" : "") + ". " + _link;

        // ---- text from the host ----------------------------------------------------------------------------------------
        public void SetText(string t)
        {
            t = (t ?? "").ToUpperInvariant().Replace(" ", "").Replace("-", "");
            Typed = t.Length > 6 ? t.Substring(0, 6) : t;
        }
        public void Blur() => Focused = null;

        public void Say(string t)
        {
            Toast = t;
            _t.SetTimeout(() => { if (Toast == t) Toast = null; }, 2400);
        }

        // ---- layout (design units) -------------------------------------------------------------------------------------
        const float MIN_W = 650, H0 = 393, PAD = 24, LEFT_W = 256, GAP = 36, CARD_GAP = 10, CARD_H = 206, BTN_H = 32;
        // the sheet: as high as a phone leaves it, in the middle of what a tablet has
        float TOP => 66 + Math.Max(0, (_sh - H0) / 2);
        float SheetW => Math.Min(_sw - 44, 780);
        float SheetX => (_sw - SheetW) / 2;
        const float SheetH = H0 - 66 - 14;
        // (a narrow screen: the left column gives way first)
        float LeftW => Math.Min(LEFT_W, (SheetW - 2 * PAD - GAP) * 0.4f);
        float LX => SheetX + PAD;
        float RX => LX + LeftW + GAP;
        float RightW => SheetW - 2 * PAD - GAP - LeftW;
        Frame CodeBox => new Frame(LX, TOP + 42, LeftW, 58);
        Frame ShareBox => new Frame(LX, TOP + 112, LeftW, 44);
        Frame FieldBox => new Frame(LX, TOP + 200, LeftW - 74, 40);
        Frame UseBox => new Frame(LX + LeftW - 64, TOP + 200, 64, 40);
        Frame CardBox(int i)
        {
            int n = Math.Max(1, _steps.Count);
            float w = Math.Min(130, (RightW - (n - 1) * CARD_GAP) / n), all = n * w + (n - 1) * CARD_GAP;
            return new Frame(RX + (RightW - all) / 2 + i * (w + CARD_GAP), TOP + 42, w, CARD_H);
        }
        Frame ClaimBox(int i) { var c = CardBox(i); return new Frame(c.X + 8, c.Bottom - BTN_H - 12, c.W - 16, BTN_H); }
        bool Can(Step s) => _loaded && !_off && !s.Got && _ready >= s.N;

        // ---- the pointer -------------------------------------------------------------------------------------------------
        string _pressed, _downId;
        public void Down(float x, float y) { _downId = _pressed = Hit(x / _k, y / _k); }
        public void Move(float x, float y) { if (_downId != null) _pressed = Hit(x / _k, y / _k) == _downId ? _downId : null; }
        public void Up(float x, float y)
        {
            string h = Hit(x / _k, y / _k), p = _downId;
            _pressed = _downId = null;
            if (h == null || h != p) { if (h == null) Focused = null; return; }
            Audio.Snd.Play("tap");
            if (h != "field") Focused = null;
            if (h == "back") { OnBack?.Invoke(); return; }
            if (h == "field") { Focused = "code"; return; }
            if (h == "retry") { _failed = false; OnRetry?.Invoke(); return; }
            if (Busy) return;
            if (h == "code") { OnCopy?.Invoke(_code); Say("Code copied!"); }
            else if (h == "share") { if (OnShare != null && !OnShare(Message)) Say("Invite copied! Paste it to a friend"); }
            else if (h == "use") { if (Typed.Length == 6) OnUse?.Invoke(Typed); else Say("A code has 6 letters or numbers"); }
            else foreach (var s in _steps) if (s.Hit == h) { OnClaim?.Invoke(s.N); return; }
        }

        string Hit(float x, float y)
        {
            bool In(Frame r, float slop = 0) => x >= r.X - slop && x < r.Right + slop && y >= r.Y - slop && y < r.Bottom + slop;
            if (In(new Frame(16, 15, 40, 40), 8)) return "back";
            if (!_loaded) return _failed && In(ShareBox, 4) ? "retry" : null;
            if (_off) return null;
            if (_code != null && In(CodeBox)) return "code";
            if (_code != null && In(ShareBox, 4)) return "share";
            if (_canEnter && In(UseBox, 4)) return "use";
            if (_canEnter && In(FieldBox, 4)) return "field";
            for (int i = 0; i < _steps.Count; i++) if (Can(_steps[i]) && In(ClaimBox(i), 6)) return _steps[i].Hit;
            return null;
        }

        // ---- the pieces --------------------------------------------------------------------------------------------------
        static readonly TextStyle HeadT = T(Display, 12.5f, "#b8844e", 1.6f), NoteT = T(Body, 11.5f, "#a97b4f"), CodeT = T(Display, 32, INK, 5),
            StepT = T(Heavy, 12.5f, INK), PrizeT = T(Display, 14.5f, INK), CountT = T(Body, 11.5f, "#a97b4f"), InputT = T(Heavy, 17, INK, 2), HintT = T(Heavy, 13.5f, "#c4a27c"),
            ToastT = T(Display, 14, INK), DoneT = T(Display, 13, "#3f9a3a"), WaitT = T(Display, 13, "#a97b4f");

        static Affine Shrink(bool held, double cx, double cy) =>
            held ? Affine.Translate(cx, cy) * Affine.ScaleBy(0.92, 0.92) * Affine.Translate(-cx, -cy) : Affine.Identity;

        // a piece: its markup made again only when what it says (its key) changes, itself used again every frame
        sealed class Art
        {
            string _key; string _svg; float _w, _h;
            readonly ScreenPiece _p;
            public Art(string id) { _p = new ScreenPiece { Id = id }; }
            public float W => _w;
            public bool Old(string key) { if (_key == key) return false; _key = key; return true; }
            public void Set(UiSvg s) => Set(s.Markup, s.W, s.H);
            public void Set(string svg, float w, float h) { _svg = svg; _w = w; _h = h; }
            public ScreenPiece At(float x, float y, float opacity, float margin) => At(x, y, opacity, margin, Affine.Identity);
            public ScreenPiece At(float x, float y, float opacity, float margin, Affine extra)
            {
                // (all of it: Staged scales the piece it's given)
                _p.Svg = _svg; _p.W = _w; _p.H = _h; _p.Opacity = opacity; _p.Margin = margin;
                _p.Transform = Affine.Translate(x, y) * extra;
                return _p;
            }
        }
        readonly Art _bg = new Art("bg"), _back = new Art("orb-back"), _title = new Art("title"), _sheet = new Art("sheet"), _codeArt = new Art("code"),
            _shareGlow = new Art("share-glow"), _share = new Art("share"), _enter = new Art("enter-text"), _field = new Art("field"), _use = new Art("use"),
            _how = new Art("how"), _friends = new Art("friends"), _toast = new Art("toast");

        readonly List<ScreenPiece> _list = new List<ScreenPiece>(32);
        public List<ScreenPiece> Pieces()
        {
            var list = _list;
            list.Clear();
            if (_bg.Old("")) _bg.Set(WoodBg(_sw, _sh), _sw, _sh);
            list.Add(_bg.At(0, 0, 1, 0));
            if (_back.Old("")) _back.Set(Xml("orb-back"), 40, 40);
            list.Add(_back.At(16, 15, 1, 6, Shrink(_pressed == "back", 20, 20)));
            if (_title.Old("")) _title.Set(Title());
            list.Add(_title.At(68, 12, 1, 6));
            if (_sheet.Old("")) _sheet.Set(Sheet());
            list.Add(_sheet.At(SheetX, TOP, 1, 8));
            // left: the code, SHARE, and a friend's code or how it works
            string code = _loaded ? _code ?? "" : _failed ? "?" : "…";
            var cb = CodeBox;
            if (_codeArt.Old(code)) _codeArt.Set(CodeArt(code));
            list.Add(_codeArt.At(cb.X, cb.Y, 1, 4, Shrink(_pressed == "code", cb.W / 2, cb.H / 2)));
            var sb = ShareBox;
            bool share = _failed || _loaded && !_off && _code != null, held = _pressed == "share" || _pressed == "retry";
            if (_shareGlow.Old("")) _shareGlow.Set(Glow(sb.W, sb.H, 16, 10), sb.W + 20, sb.H + 20);
            if (share) list.Add(_shareGlow.At(sb.X - 10, sb.Y - 10, GlowNow(), 0, Shrink(held, 10 + sb.W / 2, 10 + sb.H / 2)));
            string label = _failed ? "TRY AGAIN" : "SHARE";
            if (_share.Old(label)) _share.Set(Button(label, sb.W, sb.H, 20, !_failed));
            list.Add(_share.At(sb.X, sb.Y, share ? 1 : 0.5f, 8, Shrink(held, sb.W / 2, sb.H / 2 + 1.5f)));
            if (_canEnter && !_off)
            {
                if (_enter.Old(_giftName)) _enter.Set(EnterText());
                list.Add(_enter.At(LX, TOP + 170, 1, 2));
                bool focus = Focused != null, caret = focus && CaretOn;
                var fb = FieldBox;
                if (_field.Old(FieldKey(focus, caret))) _field.Set(FieldArt(fb.W, fb.H, focus, caret));
                list.Add(_field.At(fb.X, fb.Y, 1, 4));
                var ub = UseBox;
                if (_use.Old("")) _use.Set(Button("OK", ub.W, ub.H, 17, false));
                list.Add(_use.At(ub.X, ub.Y, Typed.Length == 6 ? 1 : 0.55f, 8, Shrink(_pressed == "use", ub.W / 2, ub.H / 2 + 1.5f)));
            }
            else
            {
                if (_how.Old(HowKey())) _how.Set(How());
                list.Add(_how.At(LX, TOP + 170, 1, 2));
            }
            // right: the prizes
            if (_friends.Old(_friendsKey.Of(_loaded ? _ready : -1, _joined, _level))) _friends.Set(Friends());
            list.Add(_friends.At(RX, TOP + 262, 1, 2));
            for (int i = 0; i < _steps.Count; i++)
            {
                var s = _steps[i];
                var c = CardBox(i);
                bool can = Can(s);
                if (s.Card.Old(s.Got ? "got" : can ? "can" : !_loaded || _ready <= 0 ? "0" : _numbers[Math.Min(_ready, 99)])) s.Card.Set(Card(s, c.W, c.H, can));
                list.Add(s.Card.At(c.X, c.Y, 1, 6));
                if (!can) continue;
                var b = ClaimBox(i);
                bool down = _pressed == s.Hit;
                if (s.Glow.Old("")) s.Glow.Set(Glow(b.W, b.H, 14, 9), b.W + 18, b.H + 18);
                list.Add(s.Glow.At(b.X - 9, b.Y - 9, GlowNow(), 0, Shrink(down, 9 + b.W / 2, 9 + b.H / 2)));
                if (s.Btn.Old("")) s.Btn.Set(Button("CLAIM", b.W, b.H, 14, false));
                list.Add(s.Btn.At(b.X, b.Y, Busy ? 0.6f : 1, 8, Shrink(down, b.W / 2, b.H / 2 + 1.5f)));
            }
            if (Toast != null)
            {
                if (_toast.Old(Toast)) _toast.Set(ToastArt(Toast, W(Toast, ToastT) + 48));
                list.Add(_toast.At((_sw - _toast.W) / 2, _sh - 50, 1, 6));
            }
            return Staged(list, _k, _staged);
        }

        float GlowNow() => (float)(0.35 + 0.65 * Motion.UpDown(_glow.GetValue()));

        static readonly string[] _numbers = MakeNumbers();
        static string[] MakeNumbers() { var n = new string[100]; for (int i = 0; i < n.Length; i++) n[i] = i.ToString(System.Globalization.CultureInfo.InvariantCulture); return n; }

        // (the changing keys made again only when what they say does: Pieces() runs every frame)
        sealed class Key3
        {
            int _a = int.MinValue, _b, _c; string _s;
            public string Of(int a, int b, int c) { if (_s == null || a != _a || b != _b || c != _c) { _a = a; _b = b; _c = c; _s = a + "|" + b + "|" + c; } return _s; }
        }
        readonly Key3 _friendsKey = new Key3(), _howKey = new Key3();
        string HowKey() => _howKey.Of(_off ? 1 : 0, _invited ? 1 : 0, _level);
        string _fieldFor, _fieldPlain, _fieldFocus, _fieldCaret;
        string FieldKey(bool focus, bool caret)
        {
            if (_fieldFor != Typed) { _fieldFor = Typed; _fieldPlain = Typed + "|"; _fieldFocus = Typed + "|f"; _fieldCaret = Typed + "|fc"; }
            return caret ? _fieldCaret : focus ? _fieldFocus : _fieldPlain;
        }

        static UiSvg Title()
        {
            var (w, h) = LetteringSize("Invite friends", 30);
            var s = new UiSvg(w, h);
            Lettering(s, "Invite friends", "gold", 30, 0, (46 - h) / 2);
            return s;
        }

        // the cream sheet (Settings'), its two headings and the line between them
        UiSvg Sheet()
        {
            float w = SheetW, h = SheetH;
            var s = new UiSvg(w, h);
            const float R = 26, RING = 2, LIP = 5, RIM = 4;
            s.Box(-RING, -RING + LIP, w + 2 * RING, h + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(-RING, -RING, w + 2 * RING, h + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(0, 0, w, h, new BoxStyle { Radius = R, Gradient = new[] { "#ffeccb", "#e2ab6c", "#b9783c" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(RIM, RIM, w - 2 * RIM, h - 2 * RIM, new BoxStyle { Radius = R - RIM, Gradient = new[] { "#fffdf6", "#fff5e2", "#fbe8c8" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            s.Text("YOUR CODE", PAD + 2, 17, HeadT);
            s.Text("PRIZES", PAD + LeftW + GAP + 2, 17, HeadT);
            s.Box(PAD + LeftW + GAP / 2 - 1, 20, 2, h - 40, new BoxStyle { Radius = 1, Background = "rgba(170,112,56,0.16)" });
            return s;
        }

        // the code in its dashed box, as a coupon
        UiSvg CodeArt(string code)
        {
            var b = CodeBox;
            var s = new UiSvg(b.W, b.H);
            s.Box(0, 0, b.W, b.H, new BoxStyle { Radius = 16, Background = "#ffe9b0" });
            s.Raw($"<rect x=\"1.5\" y=\"1.5\" width=\"{F(b.W - 3)}\" height=\"{F(b.H - 3)}\" rx=\"14.5\" fill=\"none\" stroke=\"#e0993a\" stroke-width=\"2.5\" stroke-dasharray=\"8 6\" stroke-linecap=\"round\"/>");
            s.Text(code, 2.5f, (b.H - LH(CodeT)) / 2, CodeT, b.W, 0.5f);
            return s;
        }

        const string SHARE_D = "M12 15V4 M7.5 8L12 3.5L16.5 8 M5 12.5v7h14v-7";
        static UiSvg Button(string label, float w, float h, float size, bool icon)
        {
            var s = new UiSvg(w, h);
            Plaque(s, 0, 0, w, h, "gold", Math.Min(16, h / 2.4f));
            var (lw, lh) = LetteringSize(label, size);
            float iw = icon ? 26 : 0, x = (w - lw - iw) / 2;
            if (icon) Icon(s, SHARE_D, x, (h - 22) / 2 - 1, 22);
            Lettering(s, label, "whiteB", size, x + iw, (h - lh) / 2);
            return s;
        }

        UiSvg EnterText()
        {
            var s = new UiSvg(LeftW, 104);
            s.Text("GOT A FRIEND'S CODE?", 2, 6, HeadT);
            if (_gift != null) Wrap(s, "Type it here and get " + (_gift.Kind == "chest" ? "a " : "") + _gift.Name + ".", 2, 76, LeftW - 4, NoteT);
            return s;
        }

        UiSvg How()
        {
            var s = new UiSvg(LeftW, 118);
            s.Text(_off ? "INVITES ARE CLOSED" : "HOW IT WORKS", 2, 6, HeadT);
            if (_off) { Wrap(s, "Come back later!", 2, 30, LeftW - 4, StepT); return s; }
            string[] lines = { "Share your code with a friend.", "They type it in here in their first days.", "When they reach level " + _level + ", you get a prize!" };
            float y = 30;
            for (int i = 0; i < lines.Length; i++)
            {
                s.Box(2, y, 18, 18, new BoxStyle { Radius = 9, Background = "#e0993a" });
                s.Text(_numbers[i + 1], 2, y + (18 - LH(PillT)) / 2, PillT, 18, 0.5f);
                y = Math.Max(y + 25, Wrap(s, lines[i], 27, y + 1, LeftW - 29, StepT) + 7);
            }
            return s;
        }
        static readonly TextStyle PillT = T(Display, 11.5f, "#ffffff");

        /// <summary>Text broken into lines `w` wide; the y under the last.</summary>
        static float Wrap(UiSvg s, string text, float x, float y, float w, TextStyle t)
        {
            string line = "";
            foreach (var word in text.Split(' '))
            {
                string next = line.Length == 0 ? word : line + " " + word;
                if (line.Length > 0 && W(next, t) > w) { s.Text(line, x, y, t); y += LH(t); line = word; }
                else line = next;
            }
            s.Text(line, x, y, t);
            return y + LH(t);
        }

        UiSvg FieldArt(float w, float h, bool focus, bool caret)
        {
            var s = new UiSvg(w, h);
            float bw = Bw(focus ? 2.5f : 1.5f);
            s.Box(0, 0, w, h, new BoxStyle { Radius = 12, Background = "#f6e4c6", BorderWidth = bw, BorderColor = focus ? "#f2a01e" : "#d8b486" });
            if (Typed.Length == 0) s.Text("Friend's code", 13, (h - LH(HintT)) / 2, HintT);
            else s.Text(Typed, 13, (h - LH(InputT)) / 2, InputT);
            if (caret) s.Box(13 + W(Typed, InputT), (h - LH(InputT)) / 2, 1.5f, LH(InputT), new BoxStyle { Background = INK });
            return s;
        }

        // a prize: its picture, its name, how many friends, and the tick or the friends so far (CLAIM is its own piece)
        UiSvg Card(Step st, float w, float h, bool can)
        {
            var s = new UiSvg(w, h);
            bool top = can || st.Got;
            s.Box(0, 3, w, h, new BoxStyle { Radius = 18, Background = top ? "#c98a2e" : "#dcb988" });
            s.Box(0, 0, w, h, new BoxStyle { Radius = 18, Gradient = top ? new[] { "#fffbe6", "#ffe9a8" } : new[] { "#fffdf6", "#fdebcb" }, BorderWidth = 2, BorderColor = top ? "#e0993a" : "#dcb988" });
            string friends = st.N == 1 ? "1 friend" : st.N + " friends";
            s.Text(friends, 0, 11, Fit(PrizeT, friends, w - 12), w, 0.5f);
            float px = 6, pw = w - 12, ph = 92;
            if (st.Prize.Kind == "chest") ShopArt.Contain(s, ShopArt.Chest(_chestGroup, st.Prize.Size + "-grow"), px - 4, 32, pw + 8, ph);
            else ShopArt.Contain(s, st.Prize.Kind == "gems" ? ShopArt.Gem(0) : ShopArt.Coin(0), px + pw * 0.12f, 38, pw * 0.76f, ph - 12);
            // (a narrow card: "Legendary" alone, the picture says it's a chest)
            string name = st.Prize.Name;
            if (st.Prize.Kind == "chest" && W(name, PrizeT) > (w - 12) * 1.3f) name = name.Substring(0, name.Length - 6);
            s.Text(name, 0, 130, Fit(PrizeT, name, w - 12), w, 0.5f);
            if (can) return s;
            if (st.Got)
            {
                const string got = "CLAIMED";
                var gt = Fit(DoneT, got, w - 12 - 19);
                float x = (w - W(got, gt) - 19) / 2, y = h - 12 - BTN_H / 2;
                Icon(s, "M5 13l4.5 4.5L19 7", x, y - 8, 16, "#3f9a3a", 4, false);
                s.Text(got, x + 19, y - LH(gt) / 2, gt);
            }
            else
            {
                int have = Math.Min(_loaded ? _ready : 0, st.N);
                Bar(s, 14, h - 24, w - 28, 10, 100f * have / st.N, "#f0d5a6", 1.5f, "#cf9a58", 5, new[] { "#ffe27a", "#f5a01e" });
                s.Text(have + "/" + st.N, 0, h - 26 - LH(WaitT), WaitT, w, 0.5f);
            }
            return s;
        }

        static TextStyle Fit(TextStyle t, string text, float w)
        {
            float have = W(text, t);
            return have <= w ? t : T(t.Font, t.Size * w / have, t.Color);
        }

        UiSvg Friends()
        {
            var s = new UiSvg(RightW, 40);
            string a = !_loaded ? "" : _joined == 0 ? "No friends yet. Share your code!" : (_joined == 1 ? "1 friend joined" : _joined + " friends joined") + "  ·  " + _ready + " at level " + _level + " or higher";
            s.Text(a, 0, 0, Fit(StepT, a, RightW), RightW, 0.5f);
            string b = "A friend counts once they reach level " + _level + ".";
            s.Text(b, 0, 19, Fit(CountT, b, RightW), RightW, 0.5f);
            return s;
        }

        static UiSvg ToastArt(string t, float w)
        {
            var s = new UiSvg(w, 34);
            Plaque(s, 0, 0, w, 34, "gold");
            s.Text(t, 0, (34 - LH(ToastT)) / 2, ToastT, w, 0.5f);
            return s;
        }
    }
}
