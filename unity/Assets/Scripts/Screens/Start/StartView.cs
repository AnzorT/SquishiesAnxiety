// The start of the game (2027-01-01, the user: no registering and no log in; "yes, build it with the birthday question"). Three
// questions before the house, on the grass in front of it:
//   Birthday  day, month, year, on the game's own number pad (the month: twelve names). Nothing is filled in and nothing says
//             which age is the right one; asked once ("Is that right?"), never changed after. What it does: Backend/Birthday
//   Name      a nickname: one is there already, the dice rolls another, a tap types one (Backend/Names: no rude words)
//   Friend    the first friend, from the Commons: a row you swipe, round and round, the one in the middle big and alive
//   Party     their friend is happy to meet them; LET'S GO!
// A player from before, whose birthday was never asked, gets only that (`birthdayOnly`).
//
// Made for the phone (OPTIMIZATION.md): SlotView's kept pieces; the friends in the row are their stills, shown as they are and
// only moved, and one live rig at a time, mounted on the rig's thread once its friend has come to stand in the middle; the
// confetti is plain colours that move.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Backend;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using static SquishSquad.Screens.Kit;

namespace SquishSquad.Screens
{
    public sealed class StartView : SlotView
    {
        public enum Step { Birthday, Name, Friend, Party }

        /// <summary>The answers are in (birthday "yyyy-MM-dd", nickname, the friend's id; the last two null with
        /// `birthdayOnly`): null when the game can begin, else what to tell the player.</summary>
        public Func<string, string, string, Task<string>> OnBegin;
        /// <summary>Into the game.</summary>
        public Action OnDone;
        /// <summary>"I have a squad" (null: no button): the phone's Google Play Games account's squad. Null when it's found
        /// (the app goes on by itself), else what to tell the player.</summary>
        public Func<Task<string>> OnFind;

        public Step Now { get; private set; }
        public bool Busy { get; private set; }
        /// <summary>"nick" while it's typed in (the host opens the keyboard).</summary>
        public string Focused { get; private set; }
        public bool CaretOn = true;

        readonly bool _birthdayOnly;
        readonly Random _dice;
        double _stepAt, _sayAt;
        string _say;   // (something went wrong, or needs saying: in the bubble)

        public StartView(bool birthdayOnly, float screenW, float screenH, Ticker ticker, int seed = 0) : base(screenW, screenH, ticker, MIN_W)
        {
            _birthdayOnly = birthdayOnly;
            _dice = seed == 0 ? new Random() : new Random(seed);
            _rolled = Names.Roll(_dice);
            _stepAt = _t.Now;
            MakeRow();
        }

        double Since => _t.Now - _stepAt;
        float Cx => SW / 2;

        void Go(Step s)
        {
            Now = s; _stepAt = _t.Now; _pressed = null; Focused = null; _say = null;
            if (s == Step.Friend) Settle();
            if (s == Step.Party) { _rig?.Play("happy"); _again = _t.Now; Audio.Snd.Play("sd_solve"); }
        }

        void Say(string text) { _say = text; _sayAt = _t.Now; }

        async void Begin()
        {
            if (Busy) return;
            Busy = true; _say = null;
            string wrong;
            try { wrong = OnBegin == null ? null : await OnBegin(Text, _birthdayOnly ? null : Nickname, _birthdayOnly ? null : _friends[Mid].Id); }
            catch (Exception) { wrong = "Hm, that didn't work.\nIs the internet on?"; }
            Busy = false;
            if (wrong != null) { Say(wrong); return; }
            if (_birthdayOnly) OnDone?.Invoke(); else Go(Step.Party);
        }

        async void Find()
        {
            if (Busy) return;
            Busy = true; _say = null;
            string wrong;
            try { wrong = await OnFind(); } catch (Exception) { wrong = "Hm, that didn't work.\nIs the internet on?"; }
            Busy = false;
            if (wrong != null) Say(wrong);
        }

        /// <summary>Android's back: a step back; false on the first one (the app's own).</summary>
        public bool Back()
        {
            if (Busy || Now == Step.Party) return true;
            if (Now == Step.Birthday) { if (!_sure) return false; _sure = false; return true; }
            _sure = false;
            Go(Now - 1);
            return true;
        }

        // ---- the birthday ---------------------------------------------------------------------------------------------
        static readonly string[] Months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
        static readonly string[] KeyIds = Ids("key-", 12), ConfettiIds = Ids("bit-", 44), PawIds = Ids("paw-", 3);
        string _day = "", _year = "";
        int _month, _field;      // (0: none yet; which box is being filled in: day, month, year)
        bool _sure;              // "Is that right?"

        int D => _day.Length == 0 ? 0 : int.Parse(_day);
        int Y => _year.Length < 4 ? 0 : int.Parse(_year);
        bool Ready => Birthday.Real(Y, _month, D);
        string Text => Birthday.Text(Y, _month, D);
        string Spoken => _day.TrimStart('0') + " " + Months[_month - 1] + " " + _year;

        void Key(int i)
        {
            _say = null;
            if (_field == 1) { _month = i + 1; Next(); return; }
            if (i == 9) { Erase(); return; }
            if (i == 11) { Ok(); return; }
            int n = i == 10 ? 0 : i + 1;
            if (_field == 0)
            {
                if (_day.Length == 2) _day = "";
                var d = int.Parse(_day + n);
                if (d > 31 || d == 0 && _day.Length == 1) { Say("Is that a real day?"); return; }
                _day += n;
                if (_day.Length == 2 || n > 3) Next();
            }
            else { if (_year.Length == 4) _year = ""; _year += n; }
        }
        /// <summary>On to the next box that's empty (none: it stays).</summary>
        void Next()
        {
            if (D == 0) _field = 0; else if (_month == 0) _field = 1; else _field = 2;
        }
        void Erase()
        {
            if (_field == 2 && _year.Length > 0) _year = _year.Substring(0, _year.Length - 1);
            else if (_field == 2) { _field = 1; _month = 0; }
            else if (_day.Length > 0) _day = _day.Substring(0, _day.Length - 1);
        }
        void Ok()
        {
            if (D == 0 || _month == 0) { Next(); return; }
            if (Ready) { _sure = true; _stepAt = _t.Now; return; }
            if (_year.Length == 4) Say("Is that a real day?"); else _field = 2;
        }

        // ---- the name -------------------------------------------------------------------------------------------------
        string _typed = "", _rolled;
        string Nickname => _typed.Trim().Length > 0 ? _typed : _rolled;
        // (the keyboard opens empty over a rolled one: theirs isn't typed after it)
        public string TextOf(string field) => _typed;
        public void SetText(string field, string text) { if (Now == Step.Name && !Busy) { _typed = text ?? ""; _say = null; } }
        public void Blur() => Focused = null;

        void NameDone()
        {
            Focused = null;
            if (Names.Clean(Nickname, out var why) == null) { Say(why); return; }
            Go(Step.Friend);
        }

        // ---- the row --------------------------------------------------------------------------------------------------
        sealed class Friend { public string Key, Id, Name, Hi, Choose, Happy; public ScreenPiece Still; public string ShadowId; }
        Friend[] _friends;
        readonly AnimatedValue _pos = new AnimatedValue(0);   // the row's place: 2.5 is between the third and the fourth
        bool _dragging, _down;
        float _downX, _downPos, _lastX, _speed;
        double _lastAt, _hiAt, _again;
        RigSlot _rig; ScreenPiece _live; int _shown;
        const float FRONT = 2.04f;   // the middle one's size: Stage units to a rig unit

        void MakeRow()
        {
            _friends = Buddy.Firsts.Select(k => Roster.All.FirstOrDefault(c => c.Key == k)).Where(c => c != null).Select(c => new Friend
            {
                Key = c.Key, Id = c.Id, Name = c.Name, Hi = "Hi, I'm " + c.Name + "!", Choose = "I CHOOSE " + c.Name.ToUpperInvariant() + "!",
                Happy = c.Name + " is so happy to meet you!", Still = Buddy.Still("friend-" + c.Key, c.Key, FRONT * K), ShadowId = "shade-" + c.Key,
            }).ToArray();
        }

        int Mid { get { int n = _friends.Length; return ((int)Math.Round(_pos.GetValue()) % n + n) % n; } }
        bool Still => !_dragging && Math.Abs(_pos.GetValue() - Math.Round(_pos.GetValue())) < 0.004;
        void Roll(int to) { Motion.Timing(_pos, to, 280, Easing.Out(Easing.Cubic)).Start(); }
        void Step1(int by) { Audio.Snd.Play("tap"); _say = null; Roll((int)Math.Round(_pos.GetValue()) + by); }

        /// <summary>A friend has come to stand in the middle: its rig, a hop and its hello.</summary>
        void Settle()
        {
            var key = _friends[Mid].Key;
            _hiAt = _t.Now;
            if (_rig == null || _rig.Key != key)
            {
                _rig = new RigSlot { Key = key, Later = true };
                _live = Buddy.Live("friend-live", _rig, FRONT * K);
                _shown = 0;
            }
            _rig.Play("hop");
        }

        // how big, how far from the middle and how high the ones 0, 1, 2, 3, 4 places away stand
        static readonly float[] Sizes = { 1, 0.62f, 0.47f, 0.37f, 0.33f }, Offs = { 0, 182, 307, 404, 481 }, Feet = { 319, 303, 291, 282, 276 };
        static float At(float[] of, double d) { d = Math.Min(Math.Abs(d), 3.999); int i = (int)d; return (float)(of[i] + (of[i + 1] - of[i]) * (d - i)); }

        // ---- touches --------------------------------------------------------------------------------------------------
        public override void Down(float x, float y)
        {
            base.Down(x, y);
            if (Focused != null && _pressed != "nick") Focused = null;
            _down = Now == Step.Friend && !Busy && y / K > 90 && y / K < 326;
            if (_down) { _downX = _lastX = x / K; _downPos = (float)_pos.GetValue(); _lastAt = _t.Now; _speed = 0; }
        }
        public override void Move(float x, float y)
        {
            base.Move(x, y);
            if (!_down) return;
            x /= K;
            if (!_dragging && Math.Abs(x - _downX) < 8) return;
            if (!_dragging) { _dragging = true; _pressed = null; _say = null; _downX = x; }
            double dt = Math.Max(1, _t.Now - _lastAt);
            _speed = (float)(_speed * 0.6 + (x - _lastX) / dt * 0.4);
            _lastX = x; _lastAt = _t.Now;
            _pos.SetValue(_downPos - (x - _downX) / Offs[1]);
        }
        public override void Up(float x, float y)
        {
            base.Up(x, y);
            _down = false;
            if (!_dragging) return;
            _dragging = false;
            // (a flick goes one on)
            double p = _pos.GetValue(), to = Math.Round(p - _speed * 0.55);
            if (_t.Now - _lastAt > 120) to = Math.Round(p);
            Roll((int)Math.Max(Math.Floor(p) - 1, Math.Min(Math.Ceiling(p) + 1, to)));
        }

        protected override string Hit(float x, float y)
        {
            if (Busy) return null;
            if (Now == Step.Party) return Since > 500 && In(GoBtn, x, y, 8) ? "go" : null;
            if (Now != Step.Birthday && In(BackBox, x, y, 8)) return "back";
            if (Now == Step.Birthday)
            {
                if (_sure) return In(YesBtn, x, y) ? "yes" : In(NoBtn, x, y) ? "no" : null;
                for (int i = 0; i < 12; i++) if (In(KeyBox(i), x, y, 4)) return KeyIds[i];
                for (int i = 0; i < 3; i++) if (In(DateBox(i), x, y, 6)) return DateIds[i];
                return OnFind != null && In(FindBtn, x, y, 6) ? "find" : null;
            }
            if (Now == Step.Name) return In(NickBox, x, y) ? "nick" : In(DiceBtn, x, y) ? "dice" : In(NameBtn, x, y) ? "me" : null;
            if (In(ChooseBtn, x, y)) return "choose";
            if (In(PrevBtn, x, y, 8)) return "prev";
            if (In(NextBtn, x, y, 8)) return "next";
            if (y > 130 && y < 322) for (int k = 1; k <= 3; k++) { if (Math.Abs(x - (Cx - Offs[k])) < 48) return SideIds[3 - k]; if (Math.Abs(x - (Cx + Offs[k])) < 48) return SideIds[2 + k]; }
            return null;
        }
        static readonly string[] DateIds = Ids("date-", 3), SideIds = { "side--3", "side--2", "side--1", "side-1", "side-2", "side-3" };

        protected override void Tap(string id)
        {
            if (id.StartsWith("side-", StringComparison.Ordinal)) { Step1(int.Parse(id.Substring(5))); return; }
            if (id != "go" && id != "dice") Audio.Snd.Play("tap");
            if (id.StartsWith("key-", StringComparison.Ordinal)) { Key(int.Parse(id.Substring(4))); return; }
            if (id.StartsWith("date-", StringComparison.Ordinal)) { _field = int.Parse(id.Substring(5)); _say = null; return; }
            switch (id)
            {
                case "back": Back(); break;
                case "yes": if (_birthdayOnly) Begin(); else Go(Step.Name); break;
                case "no": _sure = false; _stepAt = _t.Now; break;
                case "find": Find(); break;
                case "nick": Focused = "nick"; _say = null; break;
                case "dice": Audio.Snd.Play("popOpen"); Focused = null; _typed = ""; _rolled = Names.Roll(_dice, _rolled); _rolledAt = _t.Now; _say = null; break;
                case "me": NameDone(); break;
                case "prev": Step1(-1); break;
                case "next": Step1(1); break;
                case "choose": if (Still) Begin(); break;
                case "go": Audio.Snd.Play("popOpen"); Busy = true; OnDone?.Invoke(); break;
            }
        }
        double _rolledAt = -1e9;

        // ---- the places (the Stage's units) ---------------------------------------------------------------------------
        static readonly Frame BackBox = new Frame(16, 13, 40, 40);
        const float BW = 585, BH = 254, NW = 490, NH = 186;
        Frame Card => new Frame(Math.Max(8, Math.Min(Cx - 256, SW - BW - 14)), 90, BW, BH);
        Frame DateBox(int i) { var c = Card; return new Frame(c.X + (i == 0 ? 24 : i == 1 ? 108 : 230), c.Y + 36, i == 0 ? 74 : i == 1 ? 112 : 92, 50); }
        Frame KeyBox(int i) { var c = Card; return new Frame(c.X + 352 + i % 3 * 71, c.Y + 15 + i / 3 * 58, 62, 47); }
        Frame YesBtn { get { var c = Card; return new Frame(c.X + 306, c.Bottom - 78, 200, 50); } }
        Frame NoBtn { get { var c = Card; return new Frame(c.X + 79, c.Bottom - 78, 200, 50); } }
        Frame FindBtn => new Frame(SW - 166, SH - 39, 152, 30);
        Frame NameCard => new Frame(Cx - NW / 2, 98, NW, NH);
        Frame NickBox { get { var c = NameCard; return new Frame(c.X + 24, c.Y + 24, 358, 62); } }
        Frame DiceBtn { get { var c = NameCard; return new Frame(c.Right - 24 - 68, c.Y + 24, 68, 60); } }
        Frame NameBtn { get { var c = NameCard; return new Frame(c.X + 24, c.Bottom - 24 - 52, NW - 48, 49); } }
        Frame ChooseBtn => new Frame(Cx - 153, 332, 306, 48);
        Frame PrevBtn => new Frame(24, 190, 54, 54);
        Frame NextBtn => new Frame(SW - 78, 190, 54, 54);
        Frame GoBtn => new Frame(Cx - 122, 321, 244, 52);

        // ---- drawing --------------------------------------------------------------------------------------------------
        public override List<ScreenPiece> Pieces()
        {
            _list.Clear();
            if (Stale("bg")) Draw(new UiSvg(SW, SH).Image(AuthArt.HOUSE, 0, 0, SW, SH, "xMidYMid slice"), 0);
            Show(0, 0);
            if (Now == Step.Birthday) BirthdayPieces();
            else if (Now == Step.Name) NamePieces();
            else if (Now == Step.Friend) FriendPieces();
            else PartyPieces();
            if (Now != Step.Party) Head();
            return _list;
        }

        // the paws (which question this is), its title, the way back
        void Head()
        {
            if (!_birthdayOnly)
                for (int i = 0; i < 3; i++)
                {
                    bool on = i <= (int)Now;
                    if (Stale(PawIds[i], null, on ? 1 : 0)) Draw(Paw(on), 2);
                    Show(Cx - 50 + i * 38, 13, on ? 1 : 0.75, i == (int)Now ? Pop(Since) : 1);
                }
            string title = Now == Step.Birthday ? "When is your birthday?" : Now == Step.Name ? "Pick your nickname!" : "Pick your first friend!";
            if (Stale("title", title)) { var s = new UiSvg(460, 44); Title(s, title, 31, 2, 460); Draw(s); }
            Show(Cx - 230, _birthdayOnly ? 32 : 42);
            if (Now == Step.Birthday) return;
            if (Stale("back")) { var s = new UiSvg(40, 40); Embed(s, "orb-back", 0, 0); Draw(s); }
            Show(BackBox.X, BackBox.Y, Busy ? 0.5 : 1, Press("back"));
        }
        static UiSvg Paw(bool on)
        {
            string fill = on ? "#ffc83d" : "#e9eee6", ink = on ? "#6b3208" : "#77806f";
            return new UiSvg(24, 24).Raw($"<g fill=\"{fill}\" stroke=\"{ink}\" stroke-width=\"2\"><path d=\"M12 11.4c-3.400 0-6.700 3.600-6.700 7 0 2.500 1.800 3.600 3.600 3.600 1.300 0 2-.600 3.100-.600s1.800.600 3.100.600c1.800 0 3.600-1.100 3.600-3.600 0-3.400-3.300-7-6.700-7z\"/><ellipse cx=\"3.800\" cy=\"10.600\" rx=\"2.300\" ry=\"3\"/><ellipse cx=\"8.700\" cy=\"5\" rx=\"2.400\" ry=\"3.300\"/><ellipse cx=\"15.300\" cy=\"5\" rx=\"2.400\" ry=\"3.300\"/><ellipse cx=\"20.200\" cy=\"10.600\" rx=\"2.300\" ry=\"3\"/></g>");
        }

        // ---- the birthday's
        static readonly TextStyle BoxT = T(Display, 24, INK), KeyT = T(Display, 24, INK), MonT = T(Display, 17, INK);

        void BirthdayPieces()
        {
            var c = Card;
            Guide(c.X - 54);
            if (Stale("card", null, _sure ? 1 : 0)) Draw(_sure ? SureCard() : DateCard());
            Show(c.X, c.Y);
            if (_sure) { SureButtons(); Bubble(c.X - 54); return; }
            for (int i = 0; i < 3; i++)
            {
                var b = DateBox(i);
                bool on = _field == i;
                string v = i == 0 ? _day : i == 1 ? (_month == 0 ? "" : Months[_month - 1]) : _year;
                if (Stale(DateIds[i], v, on ? 1 : 0))
                {
                    var s = new UiSvg(b.W, b.H);
                    s.Box(0, 0, b.W, b.H, new BoxStyle { Radius = 16, Background = on ? "#ffffff" : "#fff6e2", BorderWidth = on ? 3.5f : 2.5f, BorderColor = on ? "#f0a01e" : INK });
                    var t = W(v, BoxT) > b.W - 14 ? T(Display, 24 * (b.W - 14) / W(v, BoxT), INK) : BoxT;
                    s.Text(v, 0, (b.H - LH(t)) / 2, t, b.W, 0.5f);
                    Draw(s, 2);
                }
                Show(b.X, b.Y, 1, Press(DateIds[i]));
            }
            bool months = _field == 1;
            for (int i = 0; i < 12; i++)
            {
                var b = KeyBox(i);
                if (Stale(KeyIds[i], null, months ? 1 : 0)) Draw(KeySvg(i, months, b));
                // (OK goes gold once there's a day to say OK to)
                Show(b.X, b.Y, i == 11 && !months && !(D > 0 && (_field == 0 || Y > 0)) ? 0.55 : 1, Press(KeyIds[i]));
            }
            if (OnFind != null)
            {
                var f = FindBtn;
                if (Stale("find")) Draw(Button("I HAVE A SQUAD", f, "pearl", 13));
                Show(f.X, f.Y, Busy ? 0.5 : 1, Press("find"));
            }
            Bubble(c.X - 54);
        }

        internal static UiSvg KeySvg(int i, bool month, Frame b)
        {
            var s = new UiSvg(b.W, b.H + 3);
            Plaque(s, 0, 0, b.W, b.H, i == 11 && !month ? "gold" : "pearl", 14);
            if (month) s.Text(Months[i].Substring(0, 3), 0, (b.H - LH(MonT)) / 2 - 1, MonT, b.W, 0.5f);
            else if (i == 9) s.Raw("<g fill=\"none\" stroke=\"" + INK + "\" stroke-width=\"2.400\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M28 14.500h16a2 2 0 0 1 2 2v13a2 2 0 0 1-2 2H28l-9-8.500z\"/><path d=\"M31 19.500l7.500 7.500M38.500 19.500l-7.500 7.500\"/></g>");
            else if (i == 11) { var (w, h) = LetteringSize("OK", 19); Lettering(s, "OK", "whiteB", 19, (b.W - w) / 2, (b.H - h) / 2); }
            else s.Text(i == 10 ? "0" : ((char)('1' + i)).ToString(), 0, (b.H - LH(KeyT)) / 2 - 1, KeyT, b.W, 0.5f);
            return s;
        }

        UiSvg DateCard()
        {
            var s = new UiSvg(BW, BH);
            Plaque(s, 0, 0, BW, BH, "vel", 26, 4, 2, 5);
            for (int i = 0; i < 3; i++)
            {
                var b = DateBox(i); var c = Card;
                string l = i == 0 ? "DAY" : i == 1 ? "MONTH" : "YEAR";
                var (w, _) = LetteringSize(l, 13);
                Lettering(s, l, "white", 13, b.X - c.X + (b.W - w) / 2, 14);
            }
            s.Drawing(CAKE, 76, 98, 200, 144, "0 48 220 152");
            return s;
        }
        const string CAKE = "<g stroke=\"#6b4426\" stroke-width=\"3\" stroke-linejoin=\"round\"><ellipse cx=\"110\" cy=\"178\" rx=\"104\" ry=\"15\" fill=\"#fff6e2\"/><path d=\"M30 108v62c0 9 36 16 80 16s80-7 80-16v-62z\" fill=\"#ffb0cf\"/><path d=\"M30 108c0-9 36-15 80-15s80 6 80 15v14c0 10-11 10-12 1-1 16-20 17-22 1-1 12-19 13-21 2-2 17-24 17-26 1-2 12-20 11-21-1-2 15-22 14-23-2-1 11-21 11-22-1-3 9-13 8-13-1z\" fill=\"#fff\"/></g><g stroke=\"#6b4426\" stroke-width=\"2.500\"><rect x=\"66\" y=\"74\" width=\"10\" height=\"28\" rx=\"3\" fill=\"#6fd0ff\"/><rect x=\"105\" y=\"72\" width=\"10\" height=\"30\" rx=\"3\" fill=\"#ffd34d\"/><rect x=\"144\" y=\"74\" width=\"10\" height=\"28\" rx=\"3\" fill=\"#8fe06a\"/></g><g fill=\"#ffb02e\" stroke=\"#6b4426\" stroke-width=\"2\"><path d=\"M71 73c-8-7 0-13 0-18 6 5 8 12 0 18z\"/><path d=\"M110 71c-8-7 0-13 0-18 6 5 8 12 0 18z\"/><path d=\"M149 73c-8-7 0-13 0-18 6 5 8 12 0 18z\"/></g><g fill=\"#ffd34d\" stroke=\"#6b4426\" stroke-width=\"2\"><circle cx=\"56\" cy=\"152\" r=\"6\"/><circle cx=\"92\" cy=\"160\" r=\"6\"/><circle cx=\"130\" cy=\"160\" r=\"6\"/><circle cx=\"165\" cy=\"151\" r=\"6\"/></g>";

        UiSvg SureCard()
        {
            var s = new UiSvg(BW, BH);
            Plaque(s, 0, 0, BW, BH, "vel", 26, 4, 2, 5);
            var (w, _) = LetteringSize("Is that right?", 20);
            Lettering(s, "Is that right?", "white", 20, (BW - w) / 2, 26);
            s.Box(79, 66, BW - 158, 66, new BoxStyle { Radius = 18, Background = "#fff6e2", BorderWidth = 2.5f, BorderColor = INK });
            var t = T(Display, 30, INK);
            s.Text(Spoken, 0, 66 + (66 - LH(t)) / 2, t, BW, 0.5f);
            s.Text("You can't change it later.", 0, 142, T(Heavy, 13.5f, "#fff6e2", 0, 0, TX_W), BW, 0.5f);
            return s;
        }
        void SureButtons()
        {
            var y = YesBtn; var n = NoBtn;
            if (Stale("no")) Draw(Button("CHANGE IT", n, "pearl", 17));
            Show(n.X, n.Y, Busy ? 0.5 : 1, Press("no"));
            if (Stale("yes")) Draw(Button("YES!", y, "gold", 20));
            Show(y.X, y.Y, Busy ? 0.5 : 1, Press("yes"));
        }

        // Mittens beside the birthday's card, asking: a still, breathing a little
        ScreenPiece _guide;
        void Guide(float x)
        {
            _guide ??= Buddy.Still("guide", "mittens", 1.62f * K);
            Shade("guide-shade", x, 366, 118);
            double sq = 1 + 0.012 * Math.Sin(_t.Now / 520);
            _guide.Transform = Affine.Translate(x * K, 366 * K) * Affine.ScaleBy(2 - sq, sq) * Affine.Translate(-_guide.W / 2, -_guide.H);
            _list.Add(_guide);
        }
        void Shade(string id, float x, float feet, float w, double scale = 1)
        {
            if (Stale(id)) { var s = new UiSvg(w, w * 0.2f); for (int i = 0; i < 3; i++) s.Raw($"<ellipse cx=\"{F(w / 2)}\" cy=\"{F(w * 0.1f)}\" rx=\"{F(w * (0.5f - i * 0.07f))}\" ry=\"{F(w * (0.1f - i * 0.018f))}\" fill=\"#10220c\" fill-opacity=\"0.2\"/>"); Draw(s, 0); }
            Show(x - _s.W / 2, feet - _s.H * 0.55f, 1, scale);
        }

        /// <summary>What went wrong, over whoever stands at `x`.</summary>
        void Bubble(float x, float y = 166)
        {
            if (_say == null) return;
            if (Stale("bubble", _say)) Draw(BubbleSvg(_say), 3);
            Show(Math.Max(6, Math.Min(SW - _s.W - 6, x - _s.W / 2)), y - _s.H, 1, Pop(_t.Now - _sayAt));
        }

        // ---- the name's
        static readonly string[] Front = { "biscuit", "bean", "mittens", "dunkie", "sunny" };
        static readonly string[] FrontShade = Ids("front-shade-", 5);
        ScreenPiece[] _front;
        static readonly TextStyle NickT = T(Display, 30, INK), NoteT = T(Heavy, 13, "#fff6e2", 0, 0, TX_W);

        void NamePieces()
        {
            _front ??= Front.Select((k, i) => Buddy.Still("front-" + k, k, (i == 2 ? 1.06f : 0.94f) * K)).ToArray();
            for (int i = 0; i < _front.Length; i++)
            {
                float x = Cx - 216 + i * 108, feet = i % 2 == 0 ? 384 : 376;
                Shade(FrontShade[i], x, feet, 78);
                // (each hops now and then)
                double u = (_t.Now / 2600 + i * 0.37) % 1, up = u < 0.14 ? Math.Sin(u / 0.14 * Math.PI) * 9 : 0;
                Buddy.Stand(_front[i], x * K, (float)(feet - up) * K, 1);
                _list.Add(_front[i]);
            }
            var c = NameCard; var n = NickBox; var d = DiceBtn; var b = NameBtn;
            if (Stale("name-card")) { var s = new UiSvg(NW, NH); Plaque(s, 0, 0, NW, NH, "vel", 26, 4, 2, 5); Draw(s); }
            Show(c.X, c.Y);
            bool focus = Focused != null, caret = focus && CaretOn;
            string shown = focus ? _typed : Nickname;
            if (Stale("nick", shown, (focus ? 1 : 0) + (caret ? 2 : 0)))
            {
                var s = new UiSvg(n.W, n.H);
                s.Box(0, 0, n.W, n.H, new BoxStyle { Radius = 18, Background = focus ? "#ffffff" : "#fff6e2", BorderWidth = focus ? 3.5f : 2.5f, BorderColor = focus ? "#f0a01e" : INK });
                float lh = LH(NickT), y = (n.H - lh) / 2;
                s.Text(shown, 0, y, NickT, n.W, 0.5f);
                if (caret) s.Box((n.W + W(shown, NickT)) / 2 + 1, y + 3, 2, lh - 6, new BoxStyle { Background = INK });
                Draw(s, 2);
            }
            Show(n.X, n.Y, 1, Press("nick") < 1 ? 0.98 : 1);
            if (Stale("dice")) Draw(DiceSvg(d));
            Show(d.X, d.Y, 1, Press("dice"));
            if (Stale("die")) Draw(new UiSvg(34, 34).Raw("<rect x=\"2\" y=\"2\" width=\"30\" height=\"30\" rx=\"8\" fill=\"#fff\" stroke=\"#6b4426\" stroke-width=\"2\"/><g fill=\"#ef4f8f\"><circle cx=\"10\" cy=\"10\" r=\"3\"/><circle cx=\"24\" cy=\"10\" r=\"3\"/><circle cx=\"17\" cy=\"17\" r=\"3\"/><circle cx=\"10\" cy=\"24\" r=\"3\"/><circle cx=\"24\" cy=\"24\" r=\"3\"/></g>"), 2);
            Show(d.X + 17, d.Y + 12, 1, Press("dice"));
            // (it tumbles as it's rolled)
            double turn = Math.Min(1, (_t.Now - _rolledAt) / 420);
            if (turn < 1) { float w = _s.P.W / 2, h = _s.P.H / 2; _s.P.Transform = _s.P.Transform * Affine.Translate(w, h) * Affine.Rotate(360 * (1 - Math.Pow(1 - turn, 3))) * Affine.Translate(-w, -h); }
            string note = "Don't use your real name!";
            if (Stale("nick-note")) { var s = new UiSvg(NW, 18); s.Text(note, 0, 0, NoteT, NW, 0.5f); Draw(s, 2); }
            Show(c.X, c.Y + 89);
            if (Stale("me")) Draw(Button("THAT'S ME!", b, "gold", 21));
            Show(b.X, b.Y, 1, Press("me"));
            Bubble(Cx, 302);
        }
        static UiSvg DiceSvg(Frame d)
        {
            var s = new UiSvg(d.W, d.H + 3);
            Plaque(s, 0, 0, d.W, d.H, "green", 18);
            return s;
        }

        // ---- the row's
        bool _was;
        void FriendPieces()
        {
            double pos = _pos.GetValue();
            int n = _friends.Length;
            bool still = Still;
            if (still && !_was) Settle();
            _was = still;
            // the far ones first; each once, on the side it's nearest
            for (int ring = 4; ring >= 0; ring--)
                for (int i = 0; i < n; i++)
                {
                    double d = ((i - pos) % n + n) % n;
                    if (d > n / 2.0) d -= n;
                    double far = Math.Abs(d);
                    if ((int)Math.Round(far) != ring || far > 3.9) continue;
                    float x = Cx + Math.Sign(d) * At(Offs, d), feet = At(Feet, d), size = At(Sizes, d);
                    var f = _friends[i];
                    double op = Math.Min(1, (3.9 - far) * 2.5);
                    if (Stale(f.ShadowId)) Draw(new UiSvg(180, 30).Raw("<g fill=\"#10220c\" fill-opacity=\"0.2\"><ellipse cx=\"90\" cy=\"15\" rx=\"90\" ry=\"15\"/><ellipse cx=\"90\" cy=\"15\" rx=\"76\" ry=\"12\"/></g>"), 0);
                    Show(x - 90, feet - 17, op, size);
                    if (far < 0.01 && still && Alive(x, feet)) continue;
                    Buddy.Stand(f.Still, x * K, feet * K, size);
                    f.Still.Opacity = (float)op;
                    _list.Add(f.Still);
                }
            var m = _friends[Mid];
            var p = PrevBtn; var q = NextBtn; var b = ChooseBtn;
            if (Stale("prev")) Draw(Orb("M15.500 5.500L8.500 12l7 6.500", p));
            Show(p.X, p.Y, Busy ? 0.5 : 1, Press("prev"));
            if (Stale("next")) Draw(Orb("M8.500 5.500l7 6.500-7 6.500", q));
            Show(q.X, q.Y, Busy ? 0.5 : 1, Press("next"));
            if (Stale("choose", Busy ? "ONE MOMENT..." : m.Choose)) Draw(Button(Busy ? "ONE MOMENT..." : m.Choose, b, "gold", 20));
            Show(b.X, b.Y, still && !Busy ? 1 : 0.6, Press("choose"));
            if (_say != null) { Bubble(Cx, 138); return; }
            if (!still) return;
            if (Stale("hi", m.Hi)) Draw(BubbleSvg(m.Hi, 0.24f), 3);
            Show(Cx + 74, 92, 1, Pop(_t.Now - _hiAt - 120));
        }
        static UiSvg Orb(string d, Frame b)
        {
            var s = new UiSvg(b.W, b.H + 3);
            Plaque(s, 0, 0, b.W, b.H, "gold", b.W / 2);
            Icon(s, d, (b.W - 30) / 2, (b.H - 30) / 2, 30, "#ffffff", 4);
            return s;
        }

        /// <summary>The middle one's rig, standing there; true once it's the one to see (its still, till then, and for good on a
        /// phone the rigs don't run on).</summary>
        bool Alive(float x, float feet)
        {
            if (_rig == null) return false;
            Buddy.Stand(_live, x * K, feet * K);
            _list.Add(_live);
            _shown = _rig.Mounted >= 0 ? _shown + 1 : 0;
            return _shown >= 3;
        }

        // ---- the party's
        static readonly string[] Bits = { "#ffc83d", "#ff5d9e", "#6fc8ff", "#8fe06a", "#b48cff" };
        void PartyPieces()
        {
            var f = _friends[Mid];
            double t = Since;
            if (_t.Now - _again > 2300) { _again = _t.Now; _rig?.Play("happy"); }
            Shade("party-shade", Cx, 303, 170);
            if (!Alive(Cx, 303)) { Buddy.Stand(f.Still, Cx * K, 303 * K, 1); f.Still.Opacity = 1; _list.Add(f.Still); }
            for (int i = 0; i < ConfettiIds.Length; i++)
            {
                if (Stale(ConfettiIds[i])) { _s.P.Svg = ""; _s.P.Solid = Bits[i % Bits.Length]; _s.P.W = (7 + i % 3 * 2) * K; _s.P.H = (5 + i % 2 * 3) * K; _s.P.Margin = 0; }
                double u = t / (3400 + i % 7 * 260) + i * 0.737 % 1 - 0.55;
                if (u < 0) continue;
                u %= 1;
                float x = (float)(i * 0.618 % 1 * SW + Math.Sin(u * 9 + i) * 16);
                _s.P.Transform = Affine.Translate(x * K, (-14 + u * (SH + 24)) * K) * Affine.Rotate(t / 6 + i * 57) * Affine.ScaleBy(1, 0.35 + 0.65 * Math.Abs(Math.Cos(t / 260 + i)));
                _s.P.Opacity = 1;
                _list.Add(_s.P);
            }
            if (Stale("welcome", Nickname))
            {
                var s = new UiSvg(640, 92);
                string w = "Welcome, " + (Names.Clean(Nickname, out _) ?? Nickname) + "!";
                float size = 40, lw = LetteringSize(w, size).w;
                Title(s, w, lw > 620 ? size * 620 / lw : size, 2, 640);
                var (hw, _) = LetteringSize(f.Happy, 18);
                Lettering(s, f.Happy, "white", 18, (640 - hw) / 2, 58);
                Draw(s);
            }
            Show(Cx - 320, 26, 1, Pop(t));
            var b = GoBtn;
            if (Stale("go")) Draw(Button("LET'S GO!", b, "gold", 24));
            Show(b.X, b.Y, Math.Min(1, Math.Max(0, (t - 300) / 200)), Busy ? 1 : Press("go"));
        }
    }
}
