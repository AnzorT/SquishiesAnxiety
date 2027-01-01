// Invite friends (2026-12-31, the user: "a feature where users can share the game with others, and then they receive a
// prize ... let's say special, like they receive epic chest"): the menu's gift orb opens it.
//   A party on the lawn (2027-01-01, the user picked it out of three looks, "I liked the 1st one"): ten places, each
// friend who came stands on the next one as the character they've picked on the Characters page (no names: the server
// sends none), the player's own at the front. The prizes hang on balloons over the places that earn them (1, 3, 5 and
// 10 friends), CLAIM on them once enough friends got to the level; a friend who isn't there yet has their level under
// them. Along the bottom the player's code (a tap copies it) and SHARE (the phone's share sheet: the host), and for a
// new player GOT A CODE?, which opens the field for a friend's code; the "?" says how it works.
//   What there is to show comes from the `invite` Cloud Function (functions/invites.js statusOf): SetStatus. OnShare /
// OnCopy / OnUse / OnClaim are the host's (InviteScreen).
// Speed (OPTIMIZATION.md): the lawn is a picture shown as it is; every place, balloon and button is a piece of its own,
// its markup made once and kept by what it says (Art, Kit.Staged with a cache), and the pieces are used again: a still
// frame makes no garbage (screens-test alloc). A press only shrinks a piece, a balloon only moves, a glow only fades.
// Design units: 393 tall (royal Stage; a tablet has more).
using System;
using System.Collections.Generic;
using System.Globalization;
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

        sealed class Step { public int N; public Prize Prize; public bool Got; public string Hit; public Art Balloon, Btn, Glow; }

        /// <summary>The lawns (one a season: Squishdoku's level map's), let go when the screen closes.</summary>
        public const string LawnDir = "Squishdoku/levels-";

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
        /// <summary>The player's own character (its key), at the front of the party.</summary>
        public string Me = "mittens";
        /// <summary>GOT A CODE? ("code") or how it works ("help") is open over the party.</summary>
        public string Sheet { get; private set; }

        readonly float _k, _sw, _sh;
        readonly Ticker _t;
        readonly string _chestGroup, _lawn;
        readonly AnimatedValue _glow = new AnimatedValue(0), _air = new AnimatedValue(0);
        readonly Dictionary<string, (string src, string svg)> _staged = new Dictionary<string, (string, string)>();

        // what the server said
        bool _loaded, _failed, _off, _canEnter;
        string _code, _link = "";
        int _level = 5, _ready;
        Prize _gift = new Prize { Kind = "chest", Size = "rare" };
        string _giftName = "Rare chest";
        readonly List<Step> _steps = new List<Step>();
        const int PLACES = 10;
        // who stands on each place (null: nobody yet) and, for one who doesn't count yet, their level's tag
        readonly string[] _pal = new string[PLACES], _tag = new string[PLACES], _placeKey = new string[PLACES];

        /// <summary>`chestGroup`: the group whose chests hang there (today's first, as the server gives); `season`: the
        /// menu's weather (sunny, rainy, snowy).</summary>
        public InviteView(float screenW, float screenH, Ticker ticker, string chestGroup, string season = "sunny")
        {
            _t = ticker; _chestGroup = chestGroup; _lawn = LawnDir + season;
            // (a tablet, 4:3: everything smaller, so ten places fit side by side)
            _sw = Math.Max(screenW, screenH); _sh = Math.Min(screenW, screenH);
            _k = Math.Min(StageK(screenW, screenH), _sw / MIN_W);
            _sw /= _k; _sh /= _k;
            Audio.Snd.Play("popOpen");
            Motion.Phase(_glow, 2400).Start();
            Motion.Phase(_air, 5200).Start();
            // (until the server answers: the prizes as they are by default, functions/invites.js DEFAULT_INVITE)
            AddStep(1, new Prize { Kind = "chest", Size = "epic" }, false);
            AddStep(3, new Prize { Kind = "gems", Amount = 500 }, false);
            AddStep(5, new Prize { Kind = "chest", Size = "legendary" }, false);
            AddStep(10, new Prize { Kind = "gems", Amount = 1500 }, false);
            for (int i = 0; i < PLACES; i++) { _place[i] = new Art("place-" + i); _placeKey[i] = ""; }
            Layout();
        }

        void AddStep(int n, Prize p, bool got) => _steps.Add(new Step { N = n, Prize = p, Got = got, Hit = "claim-" + n, Balloon = new Art("balloon-" + n), Btn = new Art("claim-" + n), Glow = new Art("claim-glow-" + n) });

        /// <summary>The server's answer (statusOf).</summary>
        public void SetStatus(IDictionary<string, object> s)
        {
            if (s == null) return;
            _loaded = true; _failed = false;
            _off = Prof.Get(s, "on") is bool on && !on;
            _code = Prof.Str(Prof.Get(s, "code"));
            _link = Prof.Str(Prof.Get(s, "link")) ?? "";
            _level = (int)Prof.Num(Prof.Get(s, "level"), 5);
            _ready = (int)Prof.Num(Prof.Get(s, "ready"));
            _gift = Prize.From(Prof.Get(s, "gift")); _giftName = _gift?.Name ?? "";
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
            var pals = Prof.List(Prof.Get(s, "pals"));
            for (int i = 0; i < PLACES; i++)
            {
                var m = pals != null && i < pals.Count ? Prof.Map(pals[i]) : null;
                _pal[i] = m == null ? null : KeyOf(Prof.Str(Prof.Get(m, "c")));
                int lv = (int)Prof.Num(Prof.Get(m, "lv"));
                _tag[i] = m != null && lv < _level ? "Level " + lv.ToString(CultureInfo.InvariantCulture) : null;
                _placeKey[i] = _pal[i] + "|" + _tag[i];
            }
            if (!_canEnter) { Typed = ""; Focused = null; if (Sheet == "code") Sheet = null; }
            Layout();
        }

        /// <summary>A creature's key by its id: Mittens for one that's unknown, without a still or not out (config/roster).</summary>
        static string KeyOf(string id)
        {
            var c = id == null ? null : Roster.ById(id);
            return c != null && Roster.HasLook(c.Key) && RosterConfig.IdOut(id) ? c.Key : "mittens";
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

        /// <summary>Opens GOT A CODE? ("code") or how it works ("help").</summary>
        public void Open(string sheet) => Sheet = sheet;
        /// <summary>Closes what's open over the party; false when nothing is (the host's back goes out then).</summary>
        public bool CloseSheet()
        {
            if (Sheet == null) return false;
            Sheet = null; Focused = null;
            return true;
        }

        // ---- layout (design units) -------------------------------------------------------------------------------------
        const float MIN_W = 650, H0 = 393, BAR_H = 46, BTN_W = 84, BTN_H = 28;
        float Extra => Math.Max(0, _sh - H0);
        float BarY => _sh - 59;
        float PlaceX(int i) { float edge = Math.Max(54, _sw * 0.101f); return edge + i * (_sw - 2 * edge) / (PLACES - 1); }
        float PlaceY(int i) => _sh - 112 + i % 2 * 20 - Extra * 0.2f;
        // a balloon's middle
        float AirY => 134 + Extra * 0.35f;
        float _r = 47;
        readonly List<float> _bx = new List<float>();   // the balloons' middles across
        float _headX, _headW;                            // the headline's middle and room
        Frame _codeBox, _shareBox, _enterBox;
        Frame HelpBox => new Frame(_sw - 56, 15, 40, 40);

        int PlaceOf(int step)
        {
            // (friends past the ten places: the prizes spread evenly, the number on each says how many)
            int most = _steps[_steps.Count - 1].N;
            return most <= PLACES ? _steps[step].N - 1 : _steps.Count == 1 ? PLACES - 1 : step * (PLACES - 1) / (_steps.Count - 1);
        }

        void Layout()
        {
            _bx.Clear();
            _r = 47;
            for (int i = 1; i < _steps.Count; i++) _r = Math.Min(_r, (PlaceX(PlaceOf(i)) - PlaceX(PlaceOf(i - 1))) / 2 - 5);
            _r = Math.Max(26, _r);
            for (int i = 0; i < _steps.Count; i++) _bx.Add(Math.Min(_sw - _r - 12, Math.Max(_r + 12, PlaceX(PlaceOf(i)))));
            // the headline goes where the balloons leave the most room
            float from = 0; _headW = 0;
            for (int i = 0; i <= _bx.Count; i++)
            {
                float to = i < _bx.Count ? _bx[i] - _r : _sw;
                if (to - from > _headW) { _headW = to - from; _headX = (from + to) / 2; }
                if (i < _bx.Count) from = _bx[i] + _r;
            }
            _headW -= 24;
            // the bar: the code and SHARE in the middle, room for the player at its left and GOT A CODE? at its right
            float left = 146, right = _canEnter && !_off ? 158 : 20, all = Math.Min(466, _sw - left - right), x = Math.Min((_sw - all) / 2, _sw - right - all);
            x = Math.Max(left, x);
            float code = Math.Min(190, all * 0.42f);
            _codeBox = new Frame(x, BarY, code, BAR_H);
            _shareBox = new Frame(x + code + 16, BarY, all - code - 16, BAR_H);
            _enterBox = new Frame(_sw - 142, BarY, 126, BAR_H);
        }

        // the sheet over the party
        const float SHEET_W = 400, SHEET_H = 226;
        float SheetX => (_sw - SHEET_W) / 2;
        float SheetY => (_sh - SHEET_H) / 2 - 8;
        Frame CloseBox => new Frame(SheetX + SHEET_W - 30, SheetY - 12, 40, 40);
        Frame FieldBox => new Frame(SheetX + 138, SheetY + 130, 150, 44);
        Frame UseBox => new Frame(SheetX + 300, SheetY + 130, 72, 44);

        Frame ClaimBox(int i) => new Frame(_bx[i] - BTN_W / 2, AirY + _r * 0.52f, BTN_W, BTN_H);
        bool Can(Step s) => _loaded && !_off && !s.Got && _ready >= s.N;
        bool Sharing => _loaded && !_off && _code != null;

        // ---- the pointer -------------------------------------------------------------------------------------------------
        string _pressed, _downId;
        public void Down(float x, float y) { _downId = _pressed = Hit(x / _k, y / _k); }
        public void Move(float x, float y) { if (_downId != null) _pressed = Hit(x / _k, y / _k) == _downId ? _downId : null; }
        public void Up(float x, float y)
        {
            string h = Hit(x / _k, y / _k), p = _downId;
            _pressed = _downId = null;
            if (h == null || h != p) return;
            if (h == "sheet") { Focused = null; return; }
            Audio.Snd.Play("tap");
            if (h != "field") Focused = null;
            if (h == "back") { OnBack?.Invoke(); return; }
            if (h == "close") { CloseSheet(); return; }
            if (h == "help") { Open("help"); return; }
            if (h == "enter") { Open("code"); return; }
            if (h == "field") { Focused = "code"; return; }
            if (h == "retry") { _failed = false; OnRetry?.Invoke(); return; }
            if (Busy) return;
            if (h == "code") { OnCopy?.Invoke(_code); Say("Code copied!"); }
            else if (h == "share") { if (OnShare != null && !OnShare(Message)) Say("Invite copied! Paste it to a friend"); }
            else if (h == "use") { if (Typed.Length == 6) OnUse?.Invoke(Typed); else Say("A code has 6 letters or numbers"); }
            else foreach (var s in _steps) if (s.Hit == h) { OnClaim?.Invoke(s.N); return; }
        }

        static bool In(Frame r, float x, float y, float slop = 0) => x >= r.X - slop && x < r.Right + slop && y >= r.Y - slop && y < r.Bottom + slop;
        string Hit(float x, float y)
        {
            if (Sheet != null)
            {
                if (In(CloseBox, x, y, 6)) return "close";
                if (Sheet == "code" && In(UseBox, x, y, 4)) return "use";
                if (Sheet == "code" && In(FieldBox, x, y, 4)) return "field";
                return In(new Frame(SheetX, SheetY, SHEET_W, SHEET_H), x, y) ? "sheet" : "close";   // (beside it: closed)
            }
            if (In(new Frame(16, 15, 40, 40), x, y, 8)) return "back";
            if (In(HelpBox, x, y, 8)) return "help";
            if (_failed && In(_shareBox, x, y, 4)) return "retry";
            if (!Sharing) return null;
            for (int i = 0; i < _steps.Count; i++) if (Can(_steps[i]) && (In(ClaimBox(i), x, y, 6) || In(new Frame(_bx[i] - _r, AirY - _r, 2 * _r, 2 * _r), x, y))) return _steps[i].Hit;
            if (In(_codeBox, x, y, 3)) return "code";
            if (In(_shareBox, x, y, 4)) return "share";
            if (_canEnter && In(_enterBox, x, y, 4)) return "enter";
            // (an empty place: one more friend)
            for (int i = 0; i < PLACES; i++) if (_pal[i] == null && In(new Frame(PlaceX(i) - 30, PlaceY(i) - 48, 60, 60), x, y)) return "share";
            return null;
        }

        // ---- the pieces --------------------------------------------------------------------------------------------------
        static readonly TextStyle HeadT = T(Display, 19, INK), NoteT = T(Heavy, 13.5f, INK), CapT = T(Display, 9.5f, "#b8844e", 1.2f), CodeT = T(Display, 23, INK, 4),
            InputT = T(Heavy, 17, INK, 2), HintT = T(Heavy, 13.5f, "#c4a27c"), ToastT = T(Display, 14, INK), PillT = T(Display, 11.5f, "#ffffff"), EnterT = T(Display, 15, INK),
            TagT = T(Display, 11.5f, INK), NumT = T(Display, 14, INK);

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
        readonly Art _back = new Art("orb-back"), _help = new Art("orb-help"), _title = new Art("title"), _head = new Art("headline"), _me = new Art("me"),
            _codeArt = new Art("code"), _shareGlow = new Art("share-glow"), _share = new Art("share"), _enter = new Art("enter"),
            _sheetArt = new Art("sheet"), _close = new Art("close"), _field = new Art("field"), _use = new Art("use"), _toast = new Art("toast");
        readonly Art[] _place = new Art[PLACES];
        readonly ScreenPiece _ground = new ScreenPiece { Id = "lawn", Margin = 0 }, _dim = new ScreenPiece { Id = "dim", Solid = "rgba(50,26,10,0.55)", Margin = 0 };

        readonly List<ScreenPiece> _list = new List<ScreenPiece>(40), _all = new List<ScreenPiece>(42);
        /// <summary>The lawn alone (the loading cover's: the screen's own picture).</summary>
        public ScreenPiece Lawn()
        {
            // the picture covers the screen from its middle (2340 x 1080)
            float w = _sw * _k, h = _sh * _k, c = Math.Max(w / 2340f, h / 1080f);
            _ground.Picture = _lawn; _ground.W = 2340 * c; _ground.H = 1080 * c;
            _ground.Transform = Affine.Translate((w - _ground.W) / 2, (h - _ground.H) / 2);
            return _ground;
        }

        public List<ScreenPiece> Pieces()
        {
            var list = _list;
            list.Clear();
            if (_back.Old("")) _back.Set(Xml("orb-back"), 40, 40);
            list.Add(_back.At(16, 15, 1, 6, Shrink(_pressed == "back", 20, 20)));
            if (_title.Old("")) _title.Set(Title());
            list.Add(_title.At(68, 12, 1, 6));
            var q = HelpBox;
            if (_help.Old("")) _help.Set(HelpOrb());
            list.Add(_help.At(q.X, q.Y, 1, 6, Shrink(_pressed == "help", 20, 20)));
            // the balloons (each a little later in the air than the one before), then the friends before their strings
            for (int i = 0; i < _steps.Count; i++)
            {
                var s = _steps[i];
                bool can = Can(s), down = _pressed == s.Hit;
                float bob = Bob(i);
                if (can)
                {
                    if (s.Glow.Old("")) s.Glow.Set(AirGlow());
                    list.Add(s.Glow.At(_bx[i] - _r * 1.8f, AirY - _r * 1.8f + bob, GlowNow(), 0));
                }
                if (s.Balloon.Old(s.Got ? "got" : can ? "can" : "")) s.Balloon.Set(Balloon(i, can));
                list.Add(s.Balloon.At(_bx[i] - BW / 2, AirY - _r - 16 + bob, 1, 2));
                if (!can) continue;
                var b = ClaimBox(i);
                if (s.Btn.Old("")) s.Btn.Set(Button("CLAIM", b.W, b.H, 14, false));
                list.Add(s.Btn.At(b.X, b.Y + bob, Busy ? 0.6f : 1, 8, Shrink(down, b.W / 2, b.H / 2 + 1.5f)));
            }
            // (the back row's places before the front row's)
            for (int row = 0; row < 2; row++)
                for (int i = row; i < PLACES; i += 2)
                {
                    if (_place[i].Old(_placeKey[i])) _place[i].Set(Place(i));
                    list.Add(_place[i].At(PlaceX(i) - PW / 2, PlaceY(i) - PF, 1, 2));
                }
            string head = Headline();
            if (_head.Old(head)) _head.Set(HeadArt());
            list.Add(_head.At(_headX - _head.W / 2, AirY - 27, 1, 6));
            // the player's own character at the front, and the bar
            if (_me.Old(Me)) _me.Set(MeArt());
            list.Add(_me.At(74 - 62, _sh - 108, 1, 2));
            string code = _loaded ? _code ?? "" : _failed ? "?" : "…";
            var cb = _codeBox;
            if (_codeArt.Old(_boxKey.Of(code, cb.W))) _codeArt.Set(CodeArt(code));
            list.Add(_codeArt.At(cb.X, cb.Y, 1, 8, Shrink(_pressed == "code", cb.W / 2, cb.H / 2)));
            var sb = _shareBox;
            bool share = _failed || Sharing, held = _pressed == "share" || _pressed == "retry";
            string label = _failed ? "TRY AGAIN" : "SHARE";
            if (_share.Old(_shareKey.Of(label, sb.W))) { _share.Set(Button(label, sb.W, sb.H, sb.W < 180 ? 19 : 24, !_failed)); _shareGlow.Set(Glow(sb.W, sb.H, 18, 12), sb.W + 24, sb.H + 24); }
            if (share) list.Add(_shareGlow.At(sb.X - 12, sb.Y - 12, GlowNow(), 0, Shrink(held, 12 + sb.W / 2, 12 + sb.H / 2)));
            list.Add(_share.At(sb.X, sb.Y, share ? 1 : 0.6f, 8, Shrink(held, sb.W / 2, sb.H / 2 + 1.5f)));
            if (_canEnter && !_off)
            {
                var e = _enterBox;
                if (_enter.Old("")) _enter.Set(EnterButton());
                list.Add(_enter.At(e.X, e.Y, 1, 8, Shrink(_pressed == "enter", e.W / 2, e.H / 2 + 1.5f)));
            }
            if (Sheet != null) AddSheet(list);
            if (Toast != null)
            {
                if (_toast.Old(Toast)) _toast.Set(ToastArt(Toast, W(Toast, ToastT) + 48));
                list.Add(_toast.At((_sw - _toast.W) / 2, Sheet != null ? SheetY + SHEET_H + 14 : 62, 1, 6));
            }
            Staged(list, _k, _staged);
            _all.Clear();
            _all.Add(Lawn());
            _all.AddRange(list);
            return _all;
        }

        void AddSheet(List<ScreenPiece> list)
        {
            _dim.W = _sw * _k; _dim.H = _sh * _k; _dim.Transform = Affine.Identity;
            list.Add(_dim);
            if (_sheetArt.Old(Sheet == "code" ? _giftName : _off ? "off" : _numbers[Math.Min(99, _level)])) _sheetArt.Set(Sheet == "code" ? EnterSheet() : HelpSheet());
            list.Add(_sheetArt.At(SheetX, SheetY, 1, 8));
            var x = CloseBox;
            if (_close.Old("")) _close.Set(CloseOrb());
            list.Add(_close.At(x.X, x.Y, 1, 6, Shrink(_pressed == "close", 20, 20)));
            if (Sheet != "code") return;
            bool focus = Focused != null, caret = focus && CaretOn;
            var fb = FieldBox;
            if (_field.Old(FieldKey(focus, caret))) _field.Set(FieldArt(fb.W, fb.H, focus, caret));
            list.Add(_field.At(fb.X, fb.Y, 1, 4));
            var ub = UseBox;
            if (_use.Old("")) _use.Set(Button("OK", ub.W, ub.H, 18, false));
            list.Add(_use.At(ub.X, ub.Y, Typed.Length == 6 && !Busy ? 1 : 0.55f, 8, Shrink(_pressed == "use", ub.W / 2, ub.H / 2 + 1.5f)));
        }

        float GlowNow() => (float)(0.35 + 0.65 * Motion.UpDown(_glow.GetValue()));
        float Bob(int i) => 3 * (float)Math.Sin(2 * Math.PI * (_air.GetValue() + i * 0.27));

        static readonly string[] _numbers = MakeNumbers();
        static string[] MakeNumbers() { var n = new string[100]; for (int i = 0; i < n.Length; i++) n[i] = i.ToString(System.Globalization.CultureInfo.InvariantCulture); return n; }

        // (a key of a text and a width, made again only when one changes: Pieces() runs every frame)
        sealed class TextKey
        {
            string _a, _s; float _w;
            public string Of(string a, float w) { if (_s == null || a != _a || w != _w) { _a = a; _w = w; _s = a + "|" + F(w); } return _s; }
        }
        readonly TextKey _boxKey = new TextKey(), _shareKey = new TextKey();
        string _fieldFor, _fieldPlain, _fieldFocus, _fieldCaret;
        string FieldKey(bool focus, bool caret)
        {
            if (_fieldFor != Typed) { _fieldFor = Typed; _fieldPlain = Typed + "|"; _fieldFocus = Typed + "|f"; _fieldCaret = Typed + "|fc"; }
            return caret ? _fieldCaret : focus ? _fieldFocus : _fieldPlain;
        }

        // ---- what each says ----------------------------------------------------------------------------------------------
        string _h1, _h2, _headKey;
        int _headFor = int.MinValue;
        string Headline()
        {
            int state = !_loaded ? _failed ? -2 : -1 : _off ? -3 : _ready;
            bool any = false, left = false;
            Step next = null;
            foreach (var s in _steps) { if (Can(s)) any = true; if (_ready < s.N && next == null) next = s; if (!s.Got) left = true; }
            int key = state * 4 + (any ? 2 : 0) + (left ? 1 : 0);
            if (key == _headFor && _headKey != null) return _headKey;
            _headFor = key;
            if (state == -2) { _h1 = "No connection"; _h2 = "Try again!"; }
            else if (state == -3) { _h1 = "The party is closed"; _h2 = "Come back later!"; }
            else if (state == -1 || next == null && !any) { _h1 = state == -1 ? "Invite your friends" : "What a party!"; _h2 = state == -1 ? "and win prizes!" : "You won every prize"; }
            else if (any) { _h1 = "You won a prize!"; _h2 = "Tap CLAIM"; }
            else
            {
                int more = next.N - _ready;
                _h1 = _ready == 0 && more == 1 ? "Invite a friend" : more == 1 ? "1 more friend" : more + " more friends";
                _h2 = (next.Prize.Kind == "chest" ? "for the " : "for ") + next.Prize.Name + "!";
            }
            return _headKey = _h1 + "|" + _h2;
        }

        UiSvg HeadArt()
        {
            float size = 21;
            while (size > 12 && Math.Max(LetteringSize(_h1, size).w, LetteringSize(_h2, size).w) > _headW) size -= 1;
            var (w1, h1) = LetteringSize(_h1, size);
            var (w2, h2) = LetteringSize(_h2, size);
            float w = Math.Max(w1, w2);
            var s = new UiSvg(w, h1 + h2 - 2);
            Lettering(s, _h1, "whiteB", size, (w - w1) / 2, 0);
            Lettering(s, _h2, "gold", size, (w - w2) / 2, h1 - 2);
            return s;
        }

        static UiSvg Title()
        {
            var (w, h) = LetteringSize("Invite friends", 30);
            var s = new UiSvg(w, h);
            Lettering(s, "Invite friends", "gold", 30, 0, (46 - h) / 2);
            return s;
        }

        static UiSvg HelpOrb()
        {
            var s = new UiSvg(40, 40);
            Plaque(s, 2, 2, 36, 36, "vel", 18);
            var (w, h) = LetteringSize("?", 22);
            Lettering(s, "?", "whiteB", 22, (40 - w) / 2, (40 - h) / 2);
            return s;
        }

        // the code, as on a ticket
        UiSvg CodeArt(string code)
        {
            var b = _codeBox;
            var s = new UiSvg(b.W, b.H);
            Plaque(s, 0, 0, b.W, b.H, "pearl", 16);
            s.Text("YOUR CODE", 0, 4, CapT, b.W, 0.5f);
            s.Text(code, 2, 14, Fit(CodeT, code, b.W - 20), b.W, 0.5f);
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

        UiSvg EnterButton()
        {
            var b = _enterBox;
            var s = new UiSvg(b.W, b.H);
            Plaque(s, 0, 0, b.W, b.H, "pearl", 16);
            s.Text("GOT A CODE?", 0, (b.H - LH(EnterT)) / 2, EnterT, b.W, 0.5f);
            return s;
        }

        // a creature's still standing with its feet at (x, foot), `q` of its 384 x 384 picture
        const float FOOT = 325;
        static void Stand(UiSvg s, string key, float x, float foot, float q) => s.Image("Chests/look/" + key, x - 192 * q, foot - FOOT * q, 384 * q, 384 * q);

        // a place on the lawn: its pad and who stands on it, or a plus (PW wide, its pad's middle PF down)
        const float PW = 104, PF = 88;
        UiSvg Place(int i)
        {
            var s = new UiSvg(PW, PF + 30);
            float x = PW / 2, y = PF;
            bool on = _pal[i] != null, counts = on && _tag[i] == null;
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(y + 3.5)}\" rx=\"31\" ry=\"10.5\" fill=\"{INK}\"/><ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"30\" ry=\"10\" fill=\"{(counts ? "#ffd650" : "#fff3d8")}\" stroke=\"{INK}\" stroke-width=\"2\"/>");
            if (!on)
            {
                s.Box(x - 15, y - 43, 30, 30, new BoxStyle { Radius = 15, Background = "rgba(255,255,255,0.72)", BorderWidth = 2.5f, BorderColor = "#8a5a30" });
                Icon(s, "M12 5v14 M5 12h14", x - 9, y - 37, 18, "#8a5a30", 3.6f, false);
                return s;
            }
            s.Raw($"<ellipse cx=\"{F(x)}\" cy=\"{F(y)}\" rx=\"22\" ry=\"6.5\" fill=\"{INK}\" fill-opacity=\"0.25\"/>");
            Stand(s, _pal[i], x, y + 2, 0.27f);
            if (_tag[i] != null) Pill(s, _tag[i], x, y + (i == 0 ? -7 : 9), TagT);   // (the first one: higher, clear of the player's own squishy in front of it)
            return s;
        }

        UiSvg MeArt()
        {
            var s = new UiSvg(124, 106);
            s.Raw($"<ellipse cx=\"62\" cy=\"88\" rx=\"32\" ry=\"7\" fill=\"#23400f\" fill-opacity=\"0.28\"/>");
            Stand(s, Me, 62, 89, 0.315f);
            Pill(s, "YOU", 62, 84, TagT, "gold");
            return s;
        }

        static void Pill(UiSvg s, string t, float cx, float y, TextStyle st, string look = "pearl")
        {
            float w = W(t, st) + st.Size * 1.5f, h = st.Size * 1.5f;
            Plaque(s, cx - w / 2, y, w, h, look, 999, 1.8f, 1.5f, 2);
            s.Text(t, cx - w / 2, y + (h - LH(st)) / 2, st, w, 0.5f);
        }

        // a balloon with its prize: BW wide, its middle _r + 16 down, its string down to its place
        static readonly string[] AIR = { "#ff9ec4", "#8fd0ff", "#ffd35c", "#c4a2ff" };
        float BW => 2 * _r + 44;
        UiSvg Balloon(int i, bool can)
        {
            var st = _steps[i];
            int at = PlaceOf(i);
            float cx = BW / 2, cy = _r + 16, r = _r, top = AirY - cy;
            float ex = cx + PlaceX(at) - _bx[i], ey = PlaceY(at) - top - (_pal[at] != null ? 66 : 47), y0 = cy + r;
            var s = new UiSvg(BW, Math.Max(ey, y0 + 12) + 2);
            string c = AIR[i % AIR.Length];
            s.Raw($"<path d=\"M{F(cx)} {F(y0)}C{F(cx + 9)} {F(y0 + (ey - y0) * 0.4)} {F(cx - 9)} {F(y0 + (ey - y0) * 0.7)} {F(ex)} {F(ey)}\" fill=\"none\" stroke=\"{INK}\" stroke-width=\"2\" stroke-linecap=\"round\"/>"
                + $"<path d=\"M{F(cx - 6)} {F(y0 + 7)}L{F(cx)} {F(y0 - 2)}L{F(cx + 6)} {F(y0 + 7)}Z\" fill=\"{c}\" stroke=\"{INK}\" stroke-width=\"2\" stroke-linejoin=\"round\"/>"
                + $"<ellipse cx=\"{F(cx)}\" cy=\"{F(cy)}\" rx=\"{F(r * 0.98)}\" ry=\"{F(r * 1.04)}\" fill=\"{c}\" stroke=\"{INK}\" stroke-width=\"2.5\"/>"
                + $"<ellipse cx=\"{F(cx)}\" cy=\"{F(cy + 2)}\" rx=\"{F(r * 0.8)}\" ry=\"{F(r * 0.82)}\" fill=\"#ffffff\" fill-opacity=\"0.55\"/>"
                + $"<ellipse cx=\"{F(cx - r * 0.5)}\" cy=\"{F(cy - r * 0.68)}\" rx=\"9\" ry=\"5\" fill=\"#ffffff\" fill-opacity=\"0.85\" transform=\"rotate(-35 {F(cx - r * 0.5)} {F(cy - r * 0.68)})\"/>");
            float d = r * 1.75f;
            if (st.Prize.Kind == "chest") ShopArt.Contain(s, ShopArt.Chest(_chestGroup, st.Prize.Size + "-grow"), cx - d / 2, cy - 3 - d * 0.42f, d, d * 0.84f);
            else
            {
                string coin = st.Prize.Kind == "gems" ? ShopArt.Gem(0) : ShopArt.Coin(0);
                float g = r * 0.9f, m = g * 0.8f, y = cy - 6;
                ShopArt.Contain(s, coin, cx - g * 0.95f, y - g * 0.38f, m, m);
                ShopArt.Contain(s, coin, cx + g * 0.15f, y - g * 0.38f, m, m);
                ShopArt.Contain(s, coin, cx - g / 2, y - g / 2, g, g);
            }
            if (!can) Pill(s, st.Prize.Name, cx, cy + r * 0.56f, Fit(NumT, st.Prize.Name, 2 * r + 8), "pearl");
            // how many friends it takes; a tick once it's claimed
            float nx = cx - r * 0.78f, ny = cy - r * 0.8f;
            if (st.Got)
            {
                float tx = cx + r * 0.5f, ty = cy - r - 2;
                s.Box(tx - 1.5f, ty, 27, 27, new BoxStyle { Radius = 14, Background = INK });
                s.Box(tx, ty, 24, 24, new BoxStyle { Radius = 12, Background = "#2fae4e", BorderWidth = 2, BorderColor = "#ffffff" });
                Icon(s, "M5 13l4.5 4.5L19 7", tx + 4, ty + 4, 16, "#ffffff", 4, false);
            }
            Plaque(s, nx - 13, ny - 13, 26, 26, "gold", 13, 2, 1.5f, 2);
            s.Text(st.N.ToString(CultureInfo.InvariantCulture), nx - 13, ny - LH(NumT) / 2, NumT, 26, 0.5f);
            return s;
        }

        UiSvg AirGlow()
        {
            float d = _r * 3.6f;
            var s = new UiSvg(d, d);
            var id = s.NewId("ag");
            s.Def($"<radialGradient id=\"{id}\"><stop offset=\"0.4\" stop-color=\"#fff2a8\"/><stop offset=\"1\" stop-color=\"#fff2a8\" stop-opacity=\"0\"/></radialGradient>");
            s.Raw($"<circle cx=\"{F(d / 2)}\" cy=\"{F(d / 2)}\" r=\"{F(d / 2)}\" fill=\"url(#{id})\"/>");
            return s;
        }

        // ---- the sheets --------------------------------------------------------------------------------------------------
        static UiSvg Paper(string title)
        {
            float w = SHEET_W, h = SHEET_H;
            var s = new UiSvg(w, h);
            const float R = 26, RING = 2, LIP = 5, RIM = 4;
            s.Box(-RING, -RING + LIP, w + 2 * RING, h + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(-RING, -RING, w + 2 * RING, h + 2 * RING, new BoxStyle { Radius = R + RING, Background = INK });
            s.Box(0, 0, w, h, new BoxStyle { Radius = R, Gradient = new[] { "#ffeccb", "#e2ab6c", "#b9783c" }, GradientStops = new[] { 0f, 0.5f, 1 } });
            s.Box(RIM, RIM, w - 2 * RIM, h - 2 * RIM, new BoxStyle { Radius = R - RIM, Gradient = new[] { "#fffdf6", "#fff5e2", "#fbe8c8" }, GradientStops = new[] { 0f, 0.55f, 1 } });
            var (tw, _) = LetteringSize(title, 24);
            Lettering(s, title, "gold", 24, (w - tw) / 2, 14);
            return s;
        }

        UiSvg EnterSheet()
        {
            var s = Paper("Got a friend's code?");
            if (_gift != null)
            {
                if (_gift.Kind == "chest") ShopArt.Contain(s, ShopArt.Chest(_chestGroup, _gift.Size + "-grow"), 18, 76, 112, 100);
                else ShopArt.Contain(s, _gift.Kind == "gems" ? ShopArt.Gem(0) : ShopArt.Coin(0), 32, 84, 84, 84);
                s.Text(_gift.Name, 12, 180, HeadFit(_gift.Name, 124), 124, 0.5f);
            }
            Wrap(s, _gift != null ? "Type it here and this " + (_gift.Kind == "chest" ? "chest is" : "prize is") + " yours." : "Type it here to join your friend's party.", 140, 94, 236, NoteT);
            return s;
        }
        static TextStyle HeadFit(string t, float w) => Fit(NumT, t, w);

        UiSvg HelpSheet()
        {
            var s = Paper(_off ? "The party is closed" : "How it works");
            if (_off) { Wrap(s, "Invites are closed right now. Come back later!", 40, 90, SHEET_W - 80, NoteT); return s; }
            string[] lines = { "Share your code with a friend.", "They type it in here in their first days. They join your party as the character they play.", "When they reach level " + _level + " they count, and you win the prizes on the balloons!" };
            float y = 68;
            for (int i = 0; i < lines.Length; i++)
            {
                s.Box(28, y, 22, 22, new BoxStyle { Radius = 11, Background = "#e0993a" });
                s.Text(_numbers[i + 1], 28, y + (22 - LH(PillT)) / 2, PillT, 22, 0.5f);
                y = Math.Max(y + 32, Wrap(s, lines[i], 62, y + 2, SHEET_W - 62 - 28, NoteT) + 10);
            }
            return s;
        }

        static UiSvg CloseOrb()
        {
            var s = new UiSvg(40, 40);
            Plaque(s, 2, 2, 36, 36, "vel", 18);
            Icon(s, "M6 6l12 12 M18 6L6 18", 10, 10, 20, "#ffffff", 3.4f);
            return s;
        }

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

        static TextStyle Fit(TextStyle t, string text, float w)
        {
            float have = W(text, t);
            return have <= w ? t : T(t.Font, t.Size * w / have, t.Color);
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
