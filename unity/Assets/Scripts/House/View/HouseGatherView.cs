// GATHER THE SQUAD (2026-12-22, the user: choose who lives in the house, up to 30, and send most or all of them to some
// place on the map): opened from the house map's GATHER button. The player's creatures as cards in two rows, dragged
// sideways, each with the room it's in (or "Not here"); ALL picks everyone who can live here, the ones who do first; the
// eight rooms along the bottom, the locked ones with their level; SEND HERE sends the picked ones to the room, moving in
// those not living here yet, and MOVE OUT takes them out of the house. Its pieces are Shh! Sleepover's (SleepArt).
// Pure C# (IScreenView; HouseGatherScreen puts it on screen; tools/unity/bedroom-test `gather` draws it).
// OPTIMIZATION.md: a card is drawn once and only moved, drawn again when it's picked or its room changes; only the cards
// in view are in the list, at most two new ones a frame.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Games.Sleep;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.House.View
{
    public sealed class HouseGatherView : IScreenView
    {
        public sealed class Place { public string Id, Name; public bool Open; public int Level; }

        readonly float _w, _h, _pu;
        readonly Func<double> _now;
        readonly List<string> _all;
        readonly IList<Place> _places;

        public Action OnBack;
        public Action<Func<float[]>> Sound;
        public Action<string> Haptic;
        public Func<string, string> NameOf = k => k;
        /// <summary>The room a creature is in, null when it doesn't live in the house.</summary>
        public Func<string, string> RoomOf = _ => null;
        public Func<string, string> StillOf = k => "Characters/still/" + k + ".png";
        /// <summary>A still's w / h (its cut-out's own shape), to show it unstretched.</summary>
        public Func<string, float> AspectOf = _ => 1;
        /// <summary>SEND HERE and MOVE OUT: what went wrong to say, or null when it's done.</summary>
        public Func<IList<string>, string, string> Send, MoveOut;
        public int Max = 30;
        /// <summary>The room picked to send to.</summary>
        public string To { get; private set; }

        public HouseGatherView(float wDp, float hDp, IList<string> keys, IList<Place> places, string to, Func<double> now)
        {
            _w = wDp; _h = hDp; _now = now; _pu = Math.Min(wDp / 683f, hDp / 384f);
            _all = new List<string>(keys); _places = places; To = to;
        }

        readonly List<ScreenPiece> _list = new List<ScreenPiece>();
        readonly List<string> _pick = new List<string>();
        readonly HashSet<string> _picked = new HashSet<string>();
        public IList<string> Picked => _pick;

        // ---- where things are ----
        float TileW => 84 * _pu; float TileH => 104 * _pu; float Gap => 9 * _pu; float Top => 66 * _pu;
        int Cols => (_all.Count + 1) / 2;
        float GridW => Cols * (TileW + Gap) - Gap;
        float GridX0 => Math.Max(18 * _pu, (_w - GridW) / 2);
        double ScrollMax => Math.Max(0, GridW + 36 * _pu - _w);
        (float x, float y, float w, float h) TileBox(int i) => ((float)(GridX0 + i / 2 * (TileW + Gap) - _scroll), Top + i % 2 * (TileH + Gap), TileW, TileH);
        float BarY => _h - 92 * _pu;
        (float x, float y, float w, float h) SendBtn => (_w - 172 * _pu, BarY + 42 * _pu, 158 * _pu, 38 * _pu);
        (float x, float y, float w, float h) OutBtn => (_w - 172 * _pu, BarY + 7 * _pu, 158 * _pu, 28 * _pu);
        (float x, float y, float w, float h) AllBtn => (_w - 86 * _pu, 15 * _pu, 72 * _pu, 28 * _pu);
        (float x, float y, float w, float h) PlaceBox(int i)
        {
            int per = Math.Max(1, (_places.Count + 1) / 2); float x0 = 14 * _pu, all = _w - 172 * _pu - 12 * _pu - x0, w = (all - (per - 1) * 7 * _pu) / per;
            return (x0 + i % per * (w + 7 * _pu), BarY + (7 + i / per * 38) * _pu, w, 32 * _pu);
        }
        static bool In((float x, float y, float w, float h) b, float x, float y) => x >= b.x && x <= b.x + b.w && y >= b.y && y <= b.y + b.h;
        bool OnOrb(float x, float y) => x <= 62 * _pu && y <= 60 * _pu;

        // ---- the pieces ----
        ScreenPiece _wood, _back, _title, _sub, _count, _allP, _bar, _sendP, _outP, _toast;
        readonly Dictionary<string, ScreenPiece> _tile = new Dictionary<string, ScreenPiece>(), _still = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<string, string> _tileFor = new Dictionary<string, string>();
        readonly List<ScreenPiece> _placeP = new List<ScreenPiece>(); readonly List<string> _placeFor = new List<string>();
        string _countFor, _allFor, _sendFor, _outFor;
        double _scroll, _scrollV, _scroll0; bool _drag;
        string _toastText, _toastDrawn; double _toastAt = -1e9;

        static ScreenPiece Pc(string id, float margin = 4) => new ScreenPiece { Id = "gth " + id, Margin = margin };
        static void Set(ScreenPiece p, UiSvg s) { p.Svg = s.Markup; p.W = s.W; p.H = s.H; }
        static Affine Held(bool on, (float x, float y, float w, float h) b, double k = 0.94) =>
            on ? Affine.Translate(b.x + b.w / 2, b.y + b.h / 2) * Affine.ScaleBy(k, k) * Affine.Translate(-(b.x + b.w / 2), -(b.y + b.h / 2)) : Affine.Identity;

        void Build()
        {
            _wood = new ScreenPiece { Id = "gth wood", Picture = "Yard/page/bg.jpg", W = _w, H = _h, Margin = 0 };
            _back = new ScreenPiece { Id = "gth back", Svg = SleepArt.BackOrb, W = 62, H = 66, Margin = 2 };
            _back.Transform = Affine.Translate(12 * _pu, 11 * _pu) * Affine.ScaleBy(40 * _pu / 62, 40 * _pu / 62);
            _title = Pc("title", 6); var (ts, tw, th) = SleepArt.Word("Gather the squad", 24 * _pu, "#fff6e2", SleepArt.BR2); _title.Svg = ts; _title.W = tw; _title.H = th;
            _title.Transform = Affine.Translate(60 * _pu, 8 * _pu);
            _sub = Pc("sub"); var st = new TextStyle { Font = SleepArt.Body, Size = 11 * _pu, Color = "#fff1d6" }; const string sub = "Pick your friends, then the place to send them";
            var s = new UiSvg(UiSvg.BoxWidth(sub, st) + 4, 16 * _pu); s.Text(sub, 2, (16 * _pu - UiSvg.LineBox(st)) / 2, st); Set(_sub, s);
            _sub.Transform = Affine.Translate(63 * _pu, 42 * _pu);
            _count = Pc("count"); _allP = Pc("all", 6); _sendP = Pc("send", 6); _outP = Pc("out", 6); _toast = Pc("toast", 8);
            _bar = Pc("bar", 0); s = new UiSvg(_w, 92 * _pu); s.Box(0, 0, _w, 92 * _pu + 20, new BoxStyle { Background = "rgba(74,42,24,0.72)" }); Set(_bar, s);
            _bar.Transform = Affine.Translate(0, BarY);
            for (int i = 0; i < _places.Count; i++) { _placeP.Add(Pc("place " + _places[i].Id)); _placeFor.Add(null); }
        }

        int Living() { int n = 0; foreach (var k in _all) if (RoomOf(k) != null) n++; return n; }

        public List<ScreenPiece> Pieces()
        {
            if (_wood == null) Build();
            _list.Clear();
            _list.Add(_wood);
            Tiles();
            _list.Add(_back); _list.Add(_title); _list.Add(_sub);
            string cnt = Living() + " / " + Max;
            if (_countFor != cnt)
            {
                _countFor = cnt;
                var (p, pw, ph) = SleepArt.Pill(cnt, "<path transform=\"translate(8 5) scale(.9)\" d=\"M3 11L12 4l9 7v9H3z\" fill=\"#ffb01f\" stroke=\"#8a4a06\" stroke-width=\"2.2\" stroke-linejoin=\"round\"/>", SleepArt.INK, 96);
                _count.Svg = p; _count.W = pw; _count.H = ph;
            }
            _count.Transform = Affine.Translate(AllBtn.x - 10 * _pu - _count.W * 0.8f * _pu, 16 * _pu) * Affine.ScaleBy(0.8 * _pu, 0.8 * _pu); _list.Add(_count);
            Btn(_allP, ref _allFor, _pick.Count > 0 ? "NONE" : "ALL", AllBtn, "cream", false, "all");
            _list.Add(_bar);
            for (int i = 0; i < _places.Count; i++) PlacePiece(i);
            Btn(_outP, ref _outFor, "MOVE OUT", OutBtn, "cream", _pick.Count == 0, "out");
            Btn(_sendP, ref _sendFor, _pick.Count > 0 ? "SEND " + _pick.Count + " HERE" : "SEND HERE", SendBtn, "gold", _pick.Count == 0, "send");
            Toast_();
            return _list;
        }

        void Btn(ScreenPiece p, ref string drawn, string label, (float x, float y, float w, float h) b, string kind, bool off, string id)
        {
            string key = label + off;
            if (drawn != key) { drawn = key; var s = new UiSvg(b.w, b.h * 1.15f); SleepArt.Button(s, label, 0, 0, b.w, b.h, kind, off); Set(p, s); }
            p.Transform = Held(_press == id, b) * Affine.Translate(b.x, b.y); _list.Add(p);
        }

        void Tiles()
        {
            if (!_drag && Math.Abs(_scrollV) > 0.05) { _scroll = Math.Max(0, Math.Min(ScrollMax, _scroll + _scrollV)); _scrollV *= 0.93; }
            int made = 0;
            for (int i = 0; i < _all.Count; i++)
            {
                var b = TileBox(i); if (b.x > _w + 8 || b.x + b.w < -8) continue;
                string key = _all[i], room = RoomOf(key); bool on = _picked.Contains(key);
                string want = (on ? "1" : "0") + room;
                if (!_tileFor.TryGetValue(key, out var was) || was != want)
                {
                    bool fresh = was == null;
                    if (fresh && ++made > 2) continue;   // (two new cards a frame: the page opens without a hitch)
                    if (fresh)
                    {
                        _tile[key] = Pc("tile " + key);
                        float a = AspectOf(key), bw = 66 * _pu, bh = 56 * _pu, w = Math.Min(bw, bh * a), h = w / a;
                        _still[key] = new ScreenPiece { Id = "gth still " + key, Picture = StillOf(key), W = w, H = h, Margin = 0 };
                    }
                    _tileFor[key] = want; Set(_tile[key], TileSvg(key, room, on));
                }
                var held = Held(_press == "tile:" + key && !_moved, b, 0.95); var t = _tile[key]; var st = _still[key];
                t.Transform = held * Affine.Translate(b.x, b.y); _list.Add(t);
                st.Transform = held * Affine.Translate(b.x + (TileW - st.W) / 2, b.y + 64 * _pu - st.H); _list.Add(st);
            }
        }

        // a creature's card: its picture's window, its name, the room it's in; picked: a gold edge and a tick
        UiSvg TileSvg(string key, string room, bool on)
        {
            float u = _pu, w = TileW, h = TileH; var s = new UiSvg(w, h);
            s.Box(0, 4 * u, w, h - 4 * u, new BoxStyle { Background = on ? "#a5540c" : SleepArt.BR2, Radius = 14 * u });
            s.Box(0, 0, w, h - 4 * u, new BoxStyle { Gradient = new[] { "#fffaf0", "#f6e3c4" }, Radius = 14 * u, BorderWidth = (on ? 4 : 2.5f) * u, BorderColor = on ? "#ffb01f" : SleepArt.BR2 });
            s.Box(7 * u, 6 * u, w - 14 * u, 60 * u, new BoxStyle { Gradient = room != null ? new[] { "#dff3d2", "#b5dba0" } : new[] { "#efe4d3", "#d9c7ae" }, Radius = 10 * u });
            var ns = new TextStyle { Font = SleepArt.Display, Size = 12 * u, Color = SleepArt.INK };
            Fit(s, NameOf(key), 5 * u, 67 * u, w - 10 * u, ns);
            var rs = new TextStyle { Font = SleepArt.Body, Size = 9 * u, Color = room != null ? "#3c7a2c" : "#947a5e" };
            Fit(s, room != null ? PlaceName(room) : "Not here", 5 * u, 83 * u, w - 10 * u, rs);
            if (on) s.Raw($"<circle cx=\"{UiSvg.F(w - 12 * u)}\" cy=\"{UiSvg.F(12 * u)}\" r=\"{UiSvg.F(10 * u)}\" fill=\"#4cae5c\" stroke=\"#fff\" stroke-width=\"{UiSvg.F(2.5f * u)}\"/><path transform=\"translate({UiSvg.F(w - 12 * u)} {UiSvg.F(12 * u)}) scale({UiSvg.F(u)})\" d=\"M-4.5 0.5l3 3.2 6-7\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
            return s;
        }
        static void Fit(UiSvg s, string text, float x, float y, float w, TextStyle st)
        {
            float tw = UiSvg.BoxWidth(text, st), line = UiSvg.LineBox(st); if (tw > w) st.Size *= w / tw;
            s.Text(text, x, y + (line - UiSvg.LineBox(st)) / 2, st, w, 0.5f);
        }
        string PlaceName(string id) { foreach (var p in _places) if (p.Id == id) return p.Name; return id; }

        void PlacePiece(int i)
        {
            var pl = _places[i]; var b = PlaceBox(i); bool on = pl.Id == To; int n = 0; foreach (var k in _all) if (RoomOf(k) == pl.Id) n++;
            string key = (on ? "1" : "0") + n; var p = _placeP[i];
            if (_placeFor[i] != key)
            {
                _placeFor[i] = key; var s = new UiSvg(b.w, b.h); float u = _pu;
                s.Box(0, 3 * u, b.w, b.h - 3 * u, new BoxStyle { Background = on ? "#a5540c" : "#4a2a18", Radius = 10 * u });
                s.Box(0, 0, b.w, b.h - 3 * u, new BoxStyle { Gradient = on ? new[] { "#ffe36e", "#ffb01f" } : pl.Open ? new[] { "#fffaf0", "#f3e0c2" } : new[] { "#cfc3b4", "#b3a592" }, Radius = 10 * u, BorderWidth = 2 * u, BorderColor = on ? "#a5540c" : SleepArt.BR2 });
                var st = new TextStyle { Font = SleepArt.Display, Size = 11.5f * u, Color = pl.Open ? "#5b3418" : "#6f6253" };
                Fit(s, pl.Open ? n > 0 ? pl.Name + " · " + n : pl.Name : pl.Name + " · Lv " + pl.Level.ToString(CultureInfo.InvariantCulture), 5 * u, (b.h - 3 * u - UiSvg.LineBox(st)) / 2, b.w - 10 * u, st);
                Set(p, s);
            }
            p.Transform = Held(_press == "place:" + i, b) * Affine.Translate(b.x, b.y); _list.Add(p);
        }

        public void Toast(string text) { _toastText = text; _toastAt = _now(); }
        void Toast_()
        {
            double t = _now() - _toastAt; if (_toastText == null || t > 2600) return;
            if (_toastDrawn != _toastText)
            {
                _toastDrawn = _toastText; var st = new TextStyle { Font = SleepArt.Body, Size = 13 * _pu, Color = "#fff6e4" };
                float tw = UiSvg.BoxWidth(_toastText, st) + 36 * _pu, th = 34 * _pu; var s = new UiSvg(tw, th);
                s.Box(0, 0, tw, th, new BoxStyle { Background = "rgba(40,16,4,0.92)", Radius = th / 2, BorderWidth = 2, BorderColor = "#ffd76a" });
                s.Text(_toastText, 0, (th - UiSvg.LineBox(st)) / 2, st, tw, 0.5f); Set(_toast, s);
            }
            _toast.Transform = Affine.Translate((_w - _toast.W) / 2, BarY - 44 * _pu); _toast.Opacity = (float)Math.Max(0, Math.Min(1, Math.Min(t / 150, (2600 - t) / 300))); _list.Add(_toast);
        }

        // ---- picking ----
        void Toggle(string key)
        {
            if (_picked.Remove(key)) { _pick.Remove(key); Snd(SleepSounds.Tap); return; }
            if (_pick.Count >= Max) { Toast(Max + " friends fit in the house"); Snd(FriendFull); return; }
            _picked.Add(key); _pick.Add(key); Snd(FriendPick); Haptic?.Invoke("selection");
        }
        /// <summary>ALL: everyone living here, then the others while the house has room.</summary>
        public void PickAll()
        {
            Clear();
            for (int pass = 0; pass < 2; pass++) foreach (var k in _all) if (_pick.Count < Max && RoomOf(k) != null == (pass == 0) && _picked.Add(k)) _pick.Add(k);
            if (_all.Count > Max) Toast(Max + " friends fit in the house");
        }
        void Clear() { _pick.Clear(); _picked.Clear(); }
        void Snd(Func<float[]> s) => Sound?.Invoke(s);
        // (its files, 2026-12-28: tools/sound-gen/game.mjs; after each, what stands in for it)
        static float[] FriendPick() => SquishSquad.Audio.SoundAsk.File("house/friendPick") ? null : SleepSounds.Tap();
        static float[] FriendFull() => SquishSquad.Audio.SoundAsk.File("house/friendFull") ? null : SleepSounds.Safe();
        static float[] RoomLocked() => SquishSquad.Audio.SoundAsk.File("house/roomLocked") ? null : SleepSounds.Safe();
        static float[] GatherGo() => SquishSquad.Audio.SoundAsk.File("house/gatherGo") ? null : SleepSounds.Coins();

        // ---- the finger ----
        string _press; float _dx, _dy; bool _moved;
        string At(float x, float y)
        {
            if (OnOrb(x, y)) return "back";
            if (In(AllBtn, x, y)) return "all";
            if (y >= BarY)
            {
                if (In(SendBtn, x, y)) return "send"; if (In(OutBtn, x, y)) return "out";
                for (int i = 0; i < _places.Count; i++) if (In(PlaceBox(i), x, y)) return "place:" + i;
                return null;
            }
            for (int i = 0; i < _all.Count; i++) if (In(TileBox(i), x, y)) return "tile:" + _all[i];
            return null;
        }
        public void Down(float x, float y)
        {
            _dx = x; _dy = y; _moved = false; _press = At(x, y);
            _drag = y >= Top - 6 && y < BarY; _scroll0 = _scroll; _scrollV = 0;
        }
        public void Move(float x, float y)
        {
            if (Math.Abs(x - _dx) > 10 || Math.Abs(y - _dy) > 10) _moved = true;
            if (!_drag || !_moved) return;
            double s = Math.Max(0, Math.Min(ScrollMax, _scroll0 + (_dx - x))); _scrollV = s - _scroll; _scroll = s;
        }
        public void Up(float x, float y)
        {
            var pr = _press; bool drag = _drag; _press = null; _drag = false;
            if (pr == null || At(x, y) != pr || (drag && _moved)) return;
            if (pr.StartsWith("tile:", StringComparison.Ordinal)) { Toggle(pr.Substring(5)); return; }
            if (pr.StartsWith("place:", StringComparison.Ordinal))
            {
                var pl = _places[int.Parse(pr.Substring(6), CultureInfo.InvariantCulture)];
                if (!pl.Open) { Toast("The " + pl.Name + " opens at level " + pl.Level); Snd(RoomLocked); return; }
                To = pl.Id; Snd(SleepSounds.Tap); return;
            }
            switch (pr)
            {
                case "back": Snd(SleepSounds.Tap); OnBack?.Invoke(); break;
                case "all": Snd(SleepSounds.Tap); if (_pick.Count > 0) Clear(); else PickAll(); break;
                case "send": case "out":
                    if (_pick.Count == 0) { Toast("Pick at least one friend"); Snd(FriendFull); break; }
                    var bad = pr == "send" ? Send?.Invoke(_pick, To) : MoveOut?.Invoke(_pick, To);
                    if (bad != null) { Toast(bad); Snd(FriendFull); } else { Snd(GatherGo); if (pr == "out") Clear(); }
                    break;
            }
        }
    }
}
